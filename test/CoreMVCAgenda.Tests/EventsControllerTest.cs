namespace CoreMVCAgenda.Tests
{
    using Controllers;
    using Domain.Entities;
    using Infrastructure.Abstract;
    using Microsoft.AspNetCore.Mvc;
    using Models;
    using Moq;
    using System.Linq;
    using System.Threading.Tasks;
    using Xunit;


    public class EventsControllerTest
        {
            aevent[] events;

            public EventsControllerTest()
            {
                events = new aevent[] {
                new aevent { ID = 1, title = "dentist", userID=1 },
                new aevent { ID = 2, title = "interview", userID=2 },
                new aevent { ID = 3, title = "chiro", userID=1 },
                new aevent { ID = 4, title = "super" , userID=2},
                new aevent { ID = 5, title = "pharmacy", userID=1 }
            };
            }

        public void Dispose()
        {
            events = null;
        }


        [Fact]
        public async Task IndexCheckPaginationViewModel()
        {
            //Arrange
            Mock<IEventRepository> mock = new Mock<IEventRepository>();
            mock.Setup(m => m.Events).Returns(events.AsQueryable()));
            EventsController controller = new EventsController(mock.Object);
            controller.pageSize = 3;

            // Act
            ActionResult actionresult = await controller.Index(2);

            //Assert
            var viewResult = Assert.IsType<ViewResult>(actionresult);
            var model = Assert.IsAssignableFrom<ListViewModel<aevent>> (
                viewResult.ViewData.Model);
            Assert.Equal(2, model.Items.Count());
            Assert.Equal(model.Items.First().ID, 4);
            Assert.Equal(model.Items.Last().ID, 5);
            mock.Verify(m => m.Events, Times.AtLeastOnce);



        }

        [Fact]
        public async Task CanFilterEvents()
        {
            //Arrange
            Mock<IEventRepository> mock = new Mock<IEventRepository>();
            mock.Setup(m => m.Events).Returns(events.AsQueryable());

            EventsController controller = new EventsController(mock.Object);
            controller.pageSize = 3;

            // Act
            ActionResult actionresult = await controller.Index(1);

            //Assert
            var viewResult = Assert.IsType<ViewResult>(actionresult);
            var model = Assert.IsAssignableFrom<ListViewModel<aevent>>(
                viewResult.ViewData.Model);
            Assert.Equal(3, model.Items.Count());
        }

    }
    }

