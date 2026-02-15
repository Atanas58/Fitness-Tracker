using FitnessTracker.Models.Dto;

namespace FitnessTracker.BL.Interfaces
{
    public interface IMemberCrudService
    {
        void AddMember(Member member);

        void DeleteMember(Guid id);

        List<Member> GetAllMembers();

        Member? GetById(Guid id);
    }
}
