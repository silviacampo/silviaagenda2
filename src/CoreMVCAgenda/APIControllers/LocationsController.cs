using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CoreMVCAgenda.Infrastructure.Abstract;
using CoreMVCAgenda.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace CoreMVCAgenda.APIControllers
{
    [Route("[controller]")]
    [Authorize(ActiveAuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class APILocationsController : Controller
    {
                private ILocationRepository repository;
        private IAuthProvider authProvider;

                public APILocationsController(ILocationRepository repo, IAuthProvider auth)
                {
                    repository = repo;
                    authProvider = auth;
                }

        // GET: api/locations
        [HttpGet]
        public IEnumerable<location> Get()
        {
            string name = User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;

            location[] items = repository.Locations.Where(l => name == "" || l.user.username == name).OrderByDescending(e => e.ID).ToArray();

            return items;
        }

        // GET api/locations/5
        [HttpGet("{id}", Name = "GetLocation")]
        public IActionResult Get(int id)
        {
            string name = User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;

            location item = repository.Locations.SingleOrDefault(e => e.ID == id && (name == "" || e.user.username == name));
            if (item == null)
            {
                return NotFound();
            }
            return new ObjectResult(item);
        }

        // POST api/locations
        //Content-Type: application/json;
        //{"$id":"15","title":"test111","description":"tset","userID":1,"locationID":1,"startTime":"2017-03-15T18:26:00","endTime":"2017-03-15T23:26:00","url":null,"comments":null}
        [HttpPost]
        public IActionResult Post([FromBody]location item)
        {
            if (item == null)
            {
                return BadRequest();
            }
            string name = User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;
            item.userID = authProvider.GetUser(name).ID;
            if (ModelState.IsValid)
            {
                if (this.repository.SaveLocation(item))
                {
                    return CreatedAtRoute("GetLocation", new { id = item.ID }, item);
                }
            }
            return new BadRequestObjectResult(ModelState);
        }

        // PUT api/locations/1
        //Content-Type: application/json;
        //{"$id":"15","id":1,"title":"test","description":"tset","userID":1,"user":{"$id":"16","id":1,"username":"silvia","password":"beatriz","email":"silviabeacampo@yahoo.ca","isAdmin":false,"role":0},"locationID":1,"location":{"$id":"17","id":1,"description":"test","address":"tes","postalcode":"tse","city":"tse","country":"tse","timezone":0,"aevents":[{"$ref":"15"}],"userID":1,"user":{"$ref":"16"},"label":"test - tes, tse - tse (tse)","shortLabel":"test","fullAddress":"tes, tse - tse (tse)"},"startTime":"2017-03-15T18:26:00","endTime":"2017-03-15T23:26:00","url":null,"comments":null}
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody]location item)
        {
            if (item == null || item.ID != id)
            {
                return BadRequest();
            }
            string name = User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;

            location location = repository.Locations.SingleOrDefault(e => e.ID == id && (name == "" || e.user.username == name));

            if (location == null)
            {
                return NotFound();
            }

            location.CopyFrom(item);

            if (ModelState.IsValid)
            {
                if (this.repository.SaveLocation(location))
                {
                    return new NoContentResult();
                }
            }
            return new BadRequestObjectResult(ModelState);
        }

        // DELETE api/locations/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            string name = User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;

            location location = repository.Locations.SingleOrDefault(e => e.ID == id && (name == "" || e.user.username == name));

            if (location == null)
            {
                return NotFound();
            }
            repository.DeleteLocation(location);
            return new NoContentResult();
        }
    }
    }
