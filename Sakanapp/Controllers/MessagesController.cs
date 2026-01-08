using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sakanapp.Models;

namespace Sakanapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController : ControllerBase
    {
        private readonly Db36834Context _context;

        public MessagesController(Db36834Context context)
        {
            _context = context;
        }

        // 1. إرسال رسالة جديدة
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto request)
        {
            // أ) البحث عن محادثة موجودة
            var conversation = await _context.TbConversations
                .FirstOrDefaultAsync(c =>
                    c.PropertyId == request.PropertyId &&
                    ((c.ParticipantOneId == request.SenderId && c.ParticipantTwoId == request.ReceiverId) ||
                     (c.ParticipantOneId == request.ReceiverId && c.ParticipantTwoId == request.SenderId))
                );

            // ب) لو مفيش، نعمل واحدة جديدة (بدون ID يدوي)
            if (conversation == null)
            {
                conversation = new TbConversation
                {
                    // شلنا ConversationId = ... عشان الداتا بيز هي اللي هتحطه
                    ParticipantOneId = request.SenderId,
                    ParticipantTwoId = request.ReceiverId,
                    PropertyId = request.PropertyId,
                    LastMessageAt = DateTime.Now
                };
                _context.TbConversations.Add(conversation);
                await _context.SaveChangesAsync();
            }
            else
            {
                conversation.LastMessageAt = DateTime.Now;
            }

            // ج) حفظ الرسالة (بدون ID يدوي)
            var message = new TbMessage
            {
                // شلنا MessageId = ... عشان الداتا بيز هي اللي هتحطه
                ConversationId = conversation.ConversationId,
                SenderId = request.SenderId,
                Content = request.Content,
                IsRead = false,
                SentAt = DateTime.Now
            };

            _context.TbMessages.Add(message);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم الإرسال", conversationId = conversation.ConversationId });
        }

        // 2. جلب المحادثات
        [HttpGet("my-conversations/{userId}")]
        public async Task<IActionResult> GetMyConversations(int userId)
        {
            var conversations = await _context.TbConversations
                .Include(c => c.Property)
                .Include(c => c.ParticipantOne)
                .Include(c => c.ParticipantTwo)
                .Where(c => c.ParticipantOneId == userId || c.ParticipantTwoId == userId)
                .OrderByDescending(c => c.LastMessageAt)
                .Select(c => new
                {
                    c.ConversationId,
                    PropertyName = c.Property.Title,
                    OtherPartyName = c.ParticipantOneId == userId ? c.ParticipantTwo.FullName : c.ParticipantOne.FullName,
                    Date = c.LastMessageAt
                })
                .ToListAsync();

            return Ok(conversations);
        }

        // 3. جلب الرسائل
        [HttpGet("messages/{conversationId}")]
        public async Task<IActionResult> GetMessages(int conversationId)
        {
            var messages = await _context.TbMessages
                .Where(m => m.ConversationId == conversationId)
                .OrderBy(m => m.SentAt)
                .Select(m => new
                {
                    m.SenderId,
                    m.Content,
                    Time = m.SentAt
                })
                .ToListAsync();

            return Ok(messages);
        }
    }

    public class SendMessageDto
    {
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public int PropertyId { get; set; }
        public string Content { get; set; }
    }
}