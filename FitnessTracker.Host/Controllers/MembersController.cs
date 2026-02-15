using FitnessTracker.BL.Interfaces;
using FitnessTracker.Models.Dto;
using FitnessTracker.Models.Requests;
using FluentValidation;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly IMemberCrudService _memberCrudService;
        private readonly IMapper _mapper;
        private IValidator<AddMemberRequest> _validator;

        public MembersController(
            IMemberCrudService memberCrudService,
            IMapper mapper,
            IValidator<AddMemberRequest> validator)
        {
            _memberCrudService = memberCrudService;
            _mapper = mapper;
            _validator = validator;
        }

        [HttpDelete]
        public IActionResult DeleteMember(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("ID must be a valid Guid.");
            }
            var member = _memberCrudService.GetById(id);
            if (member == null)
            {
                return NotFound($"Member with ID {id} not found.");
            }
            _memberCrudService.DeleteMember(id);
            return Ok();
        }

        [HttpGet(nameof(GetById))]
        public IActionResult GetById(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("ID must be a valid Guid.");
            }

            var member = _memberCrudService.GetById(id);

            if (member == null)
            {
                return NotFound($"Member with ID {id} not found.");
            }

            return Ok(member);
        }

        [HttpGet(nameof(GetAll))]
        public IActionResult GetAll()
        {
            var members = _memberCrudService.GetAllMembers();
            return Ok(members);
        }

        [HttpPost]
        public IActionResult AddMember([FromBody] AddMemberRequest? memberRequest)
        {
            if (memberRequest == null)
            {
                return BadRequest("Member data is null.");
            }

            var result = _validator.Validate(memberRequest);

            if (!result.IsValid)
            {
                return BadRequest(result.Errors);
            }

            var member = _mapper.Map<Member>(memberRequest);

            _memberCrudService.AddMember(member);

            return Ok();
        }
    }
}
