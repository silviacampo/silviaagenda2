//https://blogs.msdn.microsoft.com/webdev/2017/04/06/jwt-validation-and-authorization-in-asp-net-core/

//Fiddler
//GET http://localhost:8087/agenda/api/events

//Headers
//User-Agent: Fiddler
//Authorization: bearer eyJhbGciOiJSU...


using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using CoreMVCAgenda.Domain.Entities;
using CoreMVCAgenda.Infrastructure.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System;

namespace CoreMVCAgenda.APIControllers
{
    [Route("[controller]")]
    [Authorize(ActiveAuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class APIEventsController : Controller
    {
        private IEventRepository repository;
        private IAuthProvider authProvider;

        public APIEventsController(IEventRepository repo, IAuthProvider auth)
        {
            repository = repo;
            authProvider = auth;
        }

        // GET: api/events
        [HttpGet]
        public IEnumerable<aevent> Get([FromQuery]string noPage = "0")
        {
            int page = int.Parse(noPage);

            string name = User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;

            bool passed = page < 0;            

            aevent[] items;

            int pagesize = 10;

            if (passed) {
                var list = repository.Events.Where(e => (name == "" || e.user.email == name) && e.startTime < DateTime.Now).OrderByDescending(e => e.startTime);

                items = list.Skip((Math.Abs(page) -1) * pagesize).Take(pagesize).Reverse().ToArray();
            }
            else {
                var list = repository.Events.Where(e => (name == "" || e.user.email == name) && e.startTime >= DateTime.Now).OrderBy(e => e.startTime);

                items = list.Skip(page * pagesize).Take(pagesize).ToArray();
            }            
            return items;
        }

        // GET api/events/5
        [HttpGet("{id}", Name = "GetEvent")]
        public IActionResult Get(int id)
        {
            string name = User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;

            aevent item = repository.Events.SingleOrDefault(e => e.ID == id && (name == "" || e.user.email == name));
            if (item == null)
            {
                return NotFound(new { message = "Event not found" });
            }
            return new ObjectResult(item);
        }

        // POST api/events
        //Content-Type: application/json;
        //{"$id":"15","title":"test111","description":"tset","userID":1,"locationID":1,"startTime":"2017-03-15T18:26:00","endTime":"2017-03-15T23:26:00","url":null,"comments":null}
        [HttpPost]
        public IActionResult Post([FromBody]aevent item)
        {
            if (item == null)
            {
                return BadRequest();
            }

            string name = User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;
            item.userID = authProvider.GetUser(name).ID;

            if (ModelState.IsValid)
            {
                if (this.repository.SaveEvent(item))
                {
                    return CreatedAtRoute("GetEvent", new { id = item.ID }, item);
                }
            }
            return new BadRequestObjectResult(ModelState);         
        }

        // PUT api/events/1
        //Content-Type: application/json;
        //{"$id":"15","id":1,"title":"test","description":"tset","userID":1,"user":{"$id":"16","id":1,"username":"silvia","password":"beatriz","email":"silviabeacampo@yahoo.ca","isAdmin":false,"role":0},"locationID":1,"location":{"$id":"17","id":1,"description":"test","address":"tes","postalcode":"tse","city":"tse","country":"tse","timezone":0,"aevents":[{"$ref":"15"}],"userID":1,"user":{"$ref":"16"},"label":"test - tes, tse - tse (tse)","shortLabel":"test","fullAddress":"tes, tse - tse (tse)"},"startTime":"2017-03-15T18:26:00","endTime":"2017-03-15T23:26:00","url":null,"comments":null}
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody]aevent item)
        {
            if (item == null || item.ID != id)
            {
                return BadRequest();
            }
            string name = User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;
            aevent aevent = repository.Events.SingleOrDefault(l => l.ID == id && (name == "" || l.user.email == name));

            if (aevent == null)
            {
                return NotFound(new { message = "Event not found" });
            }

            aevent.CopyFrom(item);

            if (ModelState.IsValid)
            {
                if (this.repository.SaveEvent(aevent))
                {
                    return new NoContentResult();
                }
            }
            return new BadRequestObjectResult(ModelState);
        }

        // DELETE api/events/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            string name = User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;

            aevent aevent = repository.Events.SingleOrDefault(l => l.ID == id && (name == "" || l.user.email == name));
            if (aevent == null) {
                return NotFound(new { message = "Event not found" });
            }
            repository.DeleteEvent(aevent);
            return new NoContentResult();
        }
    }
}
