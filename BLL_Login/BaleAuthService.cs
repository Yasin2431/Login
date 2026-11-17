using Microsoft.EntityFrameworkCore.Update.Internal;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;
using System.Net.Http;
using System.Threading.Tasks;


namespace BLL_Login;

public class BaleAuthService
{
    private readonly string _botToken= "token bot";//token bot 
    public async Task<(bool Success, string PhoneNumber, long ChatId)> UserAuth(string randomCode, int timeOutSeconds = 300)
    {
        using (var clienHttp = new HttpClient())
        {
            long offset = 0;
            var startTime = DateTime.Now;
            bool isCodeVerified = false;
            long targetChatId = 0;
            while ((DateTime.Now - startTime).TotalSeconds < timeOutSeconds)
            {
                string url = $"https://tapi.bale.ai/bot{_botToken}/getUpdates?offset={offset}";
                var response = await clienHttp.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    using (var doc = JsonDocument.Parse(json))
                    {
                        if (doc.RootElement.TryGetProperty("result", out var result) && result.ValueKind == JsonValueKind.Array)
                        {
                            foreach (JsonElement update in result.EnumerateArray())
                            {
                                long updateId = update.GetProperty("update_id").GetInt64();
                                offset = updateId + 1;
                                if (!update.TryGetProperty("message", out JsonElement message))
                                    continue;
                                long chatId = message.GetProperty("chat").GetProperty("id").GetInt64();
                                if (!isCodeVerified)
                                {
                                    if (message.TryGetProperty("text", out var textprop))
                                    {
                                        string? userText = textprop.GetString();

                                        if (userText == randomCode)
                                        {
                                            isCodeVerified = true;
                                            targetChatId = chatId;
                                            await RequestContactAsync(targetChatId);
                                        }
                                    }

                                }
                                else if (chatId == targetChatId)
                                {
                                    if (message.TryGetProperty("contact", out JsonElement contact))
                                    {
                                        string phoneNumber = contact.GetProperty("phone_number").GetString();
                                        return (true, phoneNumber, targetChatId);
                                    }
                                }
                            }
                        }

                    }

                }
                await Task.Delay(3000);

            }
            return (false, null, 0);

        }




    }
    private async Task RequestContactAsync(long chatId)
    {
        using (var client = new HttpClient())
        {
            var keyboard = new
            {
                keyboard = new[]
                   {
                        new[]
                        {
                            new
                            {
                                text = " اشتراک‌گذاری شماره تماس",
                                request_contact = true
                            }
                        }
                    },
                resize_keyboard = true,
                one_time_keyboard = true
            };
            var payload = new
            {
                chat_id=chatId,
                text = "کد شما تایید شد ✅\nلطفاً برای تکمیل احراز هویت، شماره تماس خود را با زدن دکمه زیر ارسال کنید:",
                reply_markup = keyboard
            };
            var json=JsonSerializer.Serialize(payload);
            var content=new StringContent(json,Encoding.UTF8,"application/json");
            await client.PostAsync($"https://tapi.bale.ai/bot{_botToken}/sendMessage", content);
        }
    }
}
