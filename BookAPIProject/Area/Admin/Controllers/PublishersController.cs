using BookAPIProject.DTOs.Request;
using BookAPIProject.Models;
using BookAPIProject.Repositories.IRepository;
using BookAPIProject.Utilites;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BookAPIProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[controller]/[area]")]
    [ApiController]
    [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE_ROLE}")]
    public class PublishersController : ControllerBase
    {
        private IRepository<Publisher> _publisherRepository;

        public PublishersController(IRepository<Publisher> publisherRepository)
        {
            _publisherRepository = publisherRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var publishers = await _publisherRepository.GetAsync(cancellationToken: cancellationToken, tracked: false);

            return Ok(publishers.Select(e => new
            {
                e.Id,
                e.Name,
               
            }).AsEnumerable());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var publisher = await _publisherRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);

            if (publisher is null)
                return NotFound();

            return Ok(publisher);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] PublisherCreateRequest publisherCreateRequest, CancellationToken cancellationToken)
        {
            var publisher = publisherCreateRequest.Adapt<Publisher>();

          
            await _publisherRepository.CreateAsync(publisher,cancellationToken);
            await _publisherRepository.CommitAsync(cancellationToken);

            return CreatedAtAction(nameof(GetOne), new { publisher.Id }, new
            {
                success_notification = "Add Publisher Successfully"
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int id, [FromForm] PublisherUpdateRequest publisherUpdateRequest, CancellationToken cancellationToken)
        {
            var publisherInDB = await _publisherRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);

            if (publisherInDB is null)
                return NotFound();

           
            publisherInDB.Name = publisherUpdateRequest.Name;
           
            _publisherRepository.Update(publisherInDB);
            await _publisherRepository.CommitAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var publisher = await _publisherRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);

            if (publisher is null)
                return NotFound();

           

            _publisherRepository.Delete(publisher);
            await _publisherRepository.CommitAsync(cancellationToken);

            return NoContent();
        }

    }
}
