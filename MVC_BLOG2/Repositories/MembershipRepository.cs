using Microsoft.EntityFrameworkCore;
using MVC_BLOG2.Data;
using MVC_BLOG2.Interfaces;
using MVC_BLOG2.Models;

namespace MVC_BLOG2.Repositories
{
    public class MembershipRepository : IMembership
    {
        private readonly ApplicationContext _applicationContext;
        public async Task<IEnumerable<Membership>> GetAllMembershipsAsync()
        {
            return await _applicationContext.Memberships.OrderByDescending(e => e.Id).ToListAsync();
        }

        public async Task<Membership> GetMembershipAsync(int id)
        {
            return await _applicationContext.Memberships.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task AddMembershipAsync(Membership membership)
        {
            _applicationContext.Memberships.Add(membership);
            await _applicationContext.SaveChangesAsync();
        }

        public async Task DeleteMembershipAsync(Membership membership)
        {
            _applicationContext.Memberships.Remove(membership);
            await _applicationContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsMembershipByCodeAsync(string code)
        {
            return await _applicationContext.Memberships.AnyAsync(e => e.Code.Equals(code));
        }

        public async Task DisableMembershipCodeAsync(string code)
        {
            var currentMemberShip = await _applicationContext.Memberships.FirstOrDefaultAsync(e => e.Code.Equals(code));
            if (currentMemberShip != null)
            {
                currentMemberShip.IsEnable = false;
                await _applicationContext.SaveChangesAsync();
            }
        }

        public async Task<bool> EnableCodeMembershipByCodeAsync(string code)
        {
            var currentMemberShip = await _applicationContext.Memberships.FirstOrDefaultAsync(e => e.Code.Equals(code));
            if (currentMemberShip != null)
            {
                return currentMemberShip.IsEnable;
            }
            return false;
        }
    }
}
