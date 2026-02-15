using FitnessTracker.DL.Interfaces;
using FitnessTracker.DL.LocalDb;
using FitnessTracker.Models.Dto;

namespace FitnessTracker.DL.Repositories
{
    [Obsolete($"Please use: {nameof(MemberMongoRepository)}")]
    internal class MemberLocalRepository : IMemberRepository
    {
        public void AddMember(Member member)
        {
            StaticDb.Members.Add(member);
        }

        public void DeleteMember(Guid? id)
        {
            StaticDb.Members.RemoveAll(m => m.Id == id);
        }

        public List<Member> GetAllMembers()
        {
            return StaticDb.Members;
        }

        public Member? GetById(Guid? id)
        {
            return StaticDb.Members
                .FirstOrDefault(m =>
                    m.Id == id);
        }
    }
}
