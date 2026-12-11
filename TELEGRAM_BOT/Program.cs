using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace CoinFlipBot
{
    class Program
    {
        private static TelegramBotClient bot; // сам бот
        private static CancellationTokenSource cts; // выключатель для бота 

        static async Task Main(string[] args)
        {
            cts = new CancellationTokenSource();
            bot = new TelegramBotClient("8379160354:AAHde-msTpbNG2NfcI3Sn6BHhYbP2TdiGcE");

            var me = await bot.GetMeAsync();
            Console.WriteLine($"Бот @{me.Username} запущен!");

            // Настройки получения обновлений
            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = Array.Empty<UpdateType>()
            };

            // Запуск получения обновлений
            bot.StartReceiving(
                updateHandler: HandleUpdateAsync,
                pollingErrorHandler: HandlePollingErrorAsync,
                receiverOptions: receiverOptions,
                cancellationToken: cts.Token
            );

            Console.WriteLine("Нажмите Enter для остановки бота...");
            Console.ReadLine();

            // Остановка бота
            cts.Cancel();
        }

        private static async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            // Обработка нажатия на кнопки
            if (update.CallbackQuery != null)
            {
                await HandleCallbackQuery(update.CallbackQuery);
                return;
            }

            // Обработка текстовых сообщений
            if (update.Message?.Text != null)
            {
                await HandleMessage(update.Message);
            }
        }

        private static async Task HandleCallbackQuery(CallbackQuery callbackQuery)
        {
            var userChoice = callbackQuery.Data;

            // Если нажата кнопка "Играть снова"
            if (userChoice == "play_again")
            {
                await SendGameKeyboard(callbackQuery.Message.Chat.Id, callbackQuery.Message.MessageId);
                await bot.AnswerCallbackQueryAsync(callbackQuery.Id);
                return;
            }

            var random = new Random();
            var botChoice = random.Next(2) == 0 ? "Орёл" : "Решка";

            string resultMessage;
            if (userChoice == botChoice)
            {
                resultMessage = $"🎉 Поздравляю! Вы выиграли!\nВаш выбор: {userChoice}\nВыпало: {botChoice}";
            }
            else
            {
                resultMessage = $"😢 К сожалению, вы проиграли!\nВаш выбор: {userChoice}\nВыпало: {botChoice}";
            }

            await bot.AnswerCallbackQueryAsync(
                callbackQueryId: callbackQuery.Id,
                text: $"Выпало: {botChoice}");

            // Обновление оригинального сообщения с результатом и кнопкой "Играть снова"
            await bot.EditMessageTextAsync(
                chatId: callbackQuery.Message.Chat.Id,
                messageId: callbackQuery.Message.MessageId,
                text: resultMessage,
                replyMarkup: GetPlayAgainKeyboard());
        }

        private static async Task HandleMessage(Message message)
        {
            if (message.Text == "/start" || message.Text == "/play")
            {
                await SendGameKeyboard(message.Chat.Id);
            }
        }

        private static async Task SendGameKeyboard(long chatId, int? messageId = null)
        {
            var keyboard = new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("Орёл", "Орёл"),
                    InlineKeyboardButton.WithCallbackData("Решка", "Решка")
                }
            });

            if (messageId.HasValue)
            {
                // Обновляем существующее сообщение
                await bot.EditMessageTextAsync(
                    chatId: chatId,
                    messageId: messageId.Value,
                    text: "Выбери, кто ты: Орёл или Решка",
                    replyMarkup: keyboard);
            }
            else
            {
                // Отправляем новое сообщение
                await bot.SendTextMessageAsync(
                    chatId: chatId,
                    text: "Привет! Выбери, кто ты: Орёл или Решка",
                    replyMarkup: keyboard);
            }
        }

        private static InlineKeyboardMarkup GetPlayAgainKeyboard()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("🎮 Играть снова", "play_again")
                }
            });
        }


        // ошибки
        private static Task HandlePollingErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Ошибка: {exception.Message}");
            return Task.CompletedTask;
        }
    }
}