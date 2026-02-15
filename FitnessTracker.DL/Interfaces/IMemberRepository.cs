using FitnessTracker.Models.Dto;

namespace FitnessTracker.DL.Interfaces
{
    public interface IMemberRepository
    {
        void AddMember(Member member);

        void DeleteMember(Guid? id);

        List<Member> GetAllMembers();

        Member? GetById(Guid? id);
    }
}
