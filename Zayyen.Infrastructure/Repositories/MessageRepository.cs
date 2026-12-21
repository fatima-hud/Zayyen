namespace Zayyen.Infrastructure.Repositories
{
    public class MessageRepository : GenericRepositoryAsync<Message>, IMessageRepository
    {
        public MessageRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<bool> IsMessageFoundByComplaintAsync(int complaintId, int messageId)
        {
            var ret = await _dbContext.Messages.AnyAsync(m => m.Id == messageId && m.ComplaintId == complaintId);
            return ret;
        }
        public async Task<int> MarkAsReadAsync(string userId, int complaintId)
        {
            var res = await _dbContext.Messages.Where(e => e.ComplaintId == complaintId && e.SenderId != userId && !e.IsRead).ExecuteUpdateAsync(s =>
            s.SetProperty(x => x.IsRead, true));
            return res;
        }
        public async Task<List<Message>> GetAllMessageByComplaintIdAsync(int complaintId)
        {
            var res = await _dbContext.Messages.AsNoTracking().Include(e => e.Sender).Where(e => e.ComplaintId == complaintId).OrderBy(m => m.SentAt).ToListAsync();
            return res;
        }
    }
}
