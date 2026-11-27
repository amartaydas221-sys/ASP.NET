using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using BookStore.Data;
using BookStore.Data.Entities;
using BookStore.Models;

namespace BookStore.Controllers
{
    public class AiAssistantController : Controller
    {
        private readonly BookStoreDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private const string ChatSessionKey = "EduShelf_AiChat";

        // API Endpoint & Model Configuration
        private const string ApiEndpoint = "https://api.sandbase.ai/v1/chat/completions";
        private const string ApiKey = "sk-a3b3d5f68fb9563fa34c3435238a9bce8eb1a11832333e15bf39fa6ea6f11864";
        private const string ModelId = "deepseek/deepseek-v4.1-flash:free";

        public AiAssistantController(
            BookStoreDbContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        // ==========================================
        // 1. GET: /AiAssistant
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new AiAssistantViewModel
            {
                Messages = GetChatMessagesFromSession(),
                RecommendedBooks = await _context.Books.Take(4).ToListAsync()
            };

            return View(model);
        }

        // ==========================================
        // 2. POST: /AiAssistant/Ask
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ask(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return RedirectToAction("Index");
            }

            var messages = GetChatMessagesFromSession();

            // 1. Append User Message
            messages.Add(new AiMessageDto
            {
                Content = prompt,
                IsUser = true,
                Timestamp = DateTime.UtcNow
            });

            // 2. Query AI Service
            string aiResponse = await CallAiServiceAsync(prompt, messages);

            // 3. Append AI Response
            messages.Add(new AiMessageDto
            {
                Content = aiResponse,
                IsUser = false,
                Timestamp = DateTime.UtcNow
            });

            SaveChatMessagesToSession(messages);

            return RedirectToAction("Index");
        }

        // ==========================================
        // 3. POST: /AiAssistant/ClearChat
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearChat()
        {
            HttpContext.Session.Remove(ChatSessionKey);
            return RedirectToAction("Index");
        }

        // ==========================================
        // 4. AI SERVICE CALLER
        // ==========================================
        private async Task<string> CallAiServiceAsync(string prompt, List<AiMessageDto> history)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(60);

                var requestMessage = new HttpRequestMessage(HttpMethod.Post, ApiEndpoint);
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ApiKey);

                // Instruct the model explicitly to act as EduShelf AI
                var apiMessages = new List<object>
                {
                    new
                    {
                        role = "system",
                        content = "You are EduShelf AI, the dedicated academic advisor and textbook assistant for EduShelf Bookstore. " +
                                  "Always introduce or refer to yourself as 'EduShelf AI'. Never mention any underlying model names, providers, or companies. " +
                                  "Provide clear, structured, encouraging, and accurate advice for students on textbook selection, syllabus coverage, exam preparation, and study schedules."
                    }
                };

                // Add past conversation turns for context (up to last 8 messages)
                foreach (var m in history.TakeLast(8))
                {
                    apiMessages.Add(new
                    {
                        role = m.IsUser ? "user" : "assistant",
                        content = m.Content
                    });
                }

                var requestBody = new
                {
                    model = ModelId,
                    messages = apiMessages,
                    temperature = 0.7,
                    max_tokens = 3000
                };

                string jsonContent = JsonSerializer.Serialize(requestBody);
                requestMessage.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await client.SendAsync(requestMessage);

                if (!response.IsSuccessStatusCode)
                {
                    return "EduShelf AI is currently experiencing high demand. Please try again in a few moments.";
                }

                string responseString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(responseString);
                var root = doc.RootElement;

                if (root.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var choice = choices[0];
                    if (choice.TryGetProperty("message", out var msgObj))
                    {
                        if (msgObj.TryGetProperty("content", out var contentElem) && !string.IsNullOrWhiteSpace(contentElem.GetString()))
                        {
                            return contentElem.GetString()!;
                        }
                        else if (msgObj.TryGetProperty("reasoning_content", out var reasoningElem) && !string.IsNullOrWhiteSpace(reasoningElem.GetString()))
                        {
                            return reasoningElem.GetString()!;
                        }
                    }
                }

                return "EduShelf AI completed processing, but no response was returned. Please try asking again.";
            }
            catch (Exception)
            {
                return "EduShelf AI service is temporarily unavailable. Please check your internet connection and try again.";
            }
        }

        // ==========================================
        // 5. SESSION HELPERS
        // ==========================================
        private List<AiMessageDto> GetChatMessagesFromSession()
        {
            var sessionData = HttpContext.Session.GetString(ChatSessionKey);
            if (string.IsNullOrEmpty(sessionData))
            {
                return new List<AiMessageDto>();
            }

            try
            {
                return JsonSerializer.Deserialize<List<AiMessageDto>>(sessionData) ?? new List<AiMessageDto>();
            }
            catch
            {
                return new List<AiMessageDto>();
            }
        }

        private void SaveChatMessagesToSession(List<AiMessageDto> messages)
        {
            var sessionData = JsonSerializer.Serialize(messages);
            HttpContext.Session.SetString(ChatSessionKey, sessionData);
        }
    }
}