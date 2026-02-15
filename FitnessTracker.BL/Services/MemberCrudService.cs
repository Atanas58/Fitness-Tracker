using FitnessTracker.BL.Interfaces;
using FitnessTracker.DL.Interfaces;
using FitnessTracker.Models.Dto;

namespace FitnessTracker.BL.Services
{
    internal class MemberCrudService : IMemberCrudService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberCrudService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public void AddMember(Member member)
        {
            if (member == null) return;

            if (member?.Id == null || member.Id == Guid.Empty)
            {
                member!.Id = Guid.NewGuid();
            }

            _memberRepository.AddMember(member);
        }

        public void DeleteMember(Guid id)
        {
            _memberRepository.DeleteMember(id);
        }

        public List<Member> GetAllMembers()
        {
            return _memberRepository.GetAllMembers();
        }

        public Member? GetById(Guid id)
        {
            return _memberRepository.GetById(id);
        }
    }
}
