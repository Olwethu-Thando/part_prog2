using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace part_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ArrayList reply = new ArrayList();
        ArrayList ignore = new ArrayList();
        user_name check_name = new user_name();

        // NEW CLASSES
        ChatHelper chatHelper;
        FileManager fileManager = new FileManager();
        TextCleaner cleaner = new TextCleaner();
        InterestManager interestManager = new InterestManager();

        string username = string.Empty;
        int counting = 0;
        private string last_response;
        private string pre_question;

        public MainWindow()
        {
            InitializeComponent();

            // initial screen state
            username_grid.Opacity = 1;
            chat_grid.Opacity = 0;
            chat_grid.Visibility = Visibility.Hidden;

            home_grid.Visibility = Visibility.Visible;

            // load data
            new respond(reply, ignore);

            chatHelper = new ChatHelper(chats);

            voice_greeting greet = new voice_greeting();
            greet.greet();

            AnimateBackground();
        }

        // BACKGROUND ANIMATION
        private void AnimateBackground()
        {
            ColorAnimation colorAnimation = new ColorAnimation
            {
                From = Colors.Pink,
                To = Colors.AliceBlue,
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            SolidColorBrush brush1 = new SolidColorBrush(Colors.Pink);
            SolidColorBrush brush2 = new SolidColorBrush(Colors.Pink);

            username_grid.Background = brush1;
            chat_grid.Background = brush2;

            brush1.BeginAnimation(SolidColorBrush.ColorProperty, colorAnimation);
        }

        // NAVIGATE TO NAME SCREEN
        private void proceed(object sender, RoutedEventArgs e)
        {
            home_grid.Visibility = Visibility.Hidden;
            username_grid.Visibility = Visibility.Visible;
        }

        // ✅ FIXED SUBMIT NAME
        private void submit_name(object sender, RoutedEventArgs e)
        {
            string nameInput = usernames_input.Text.Trim();

            // VALIDATION FIRST
            if (string.IsNullOrWhiteSpace(nameInput))
            {
                MessageBox.Show("Please enter your name before continuing.",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
                return;
            }

            // save username properly
            username = check_name.submit_name(usernames_input, chats);

            // SWITCH SCREEN ONLY AFTER SUCCESS
            username_grid.Visibility = Visibility.Hidden;
            chat_grid.Visibility = Visibility.Visible;
            chat_grid.Opacity = 1;

            // WELCOME MESSAGE FIX
            chatHelper.DisplayMessage("ChatBot", "Welcome " + username + " 👋");
        }

        // SEND MESSAGE
        private void send(object sender, RoutedEventArgs e)
        {
            string rawQuestion = question.Text;

            if (string.IsNullOrWhiteSpace(rawQuestion))
            {
                chatHelper.DisplayMessage("ChatBot", "Please ask a question.");
                return;
            }

            string questions = cleaner.RemoveSpecialCharacters(rawQuestion);

            // show user message
            chatHelper.DisplayMessage(username, rawQuestion);

            // AI processing
            ai_check(questions);

            // SAVE CONTEXT AFTER PROCESSING (IMPORTANT FIX)
            pre_question = questions;

            question.Clear();
        }

        private void auto_show_interest()
        {
            throw new NotImplementedException();
        }

        // AI LOGIC (UNCHANGED FUNCTIONALITY)
        private void ai_check(string questions)
        {
            if (string.IsNullOrWhiteSpace(questions))
            {
                chatHelper.DisplayMessage("ChatBot", "Please enter a valid question.");
                return;
            }

            questions = questions.ToLower();

            // ✅ CONTEXT MEMORY FIX ("tell me more")
            if (questions.Contains("tell me more") ||
                questions.Contains("more") ||
                questions.Contains("continue") ||
                questions.Contains("explain") ||
                questions.Contains("elaborate"))
            {
                questions = pre_question;
            }

            string[] words = questions
                .Split(new char[] { ' ', ',', '.', '?', '!', ';', ':' },
                StringSplitOptions.RemoveEmptyEntries);

            bool found = false;
            string message = "";

            Random indexer = new Random();

            List<string> per_word = new List<string>();
            List<string> answers_found = new List<string>();

            foreach (string word in words)
            {
                if (word.Length < 3 || ignore.Contains(word.ToLower()))
                    continue;

                per_word.Clear();

                foreach (string answer in reply)
                {
                    if (answer.ToLower().Contains(word))
                    {
                        per_word.Add(answer);
                    }
                }

                if (per_word.Count > 0)
                {
                    found = true;

                    string selected = per_word[indexer.Next(per_word.Count)];

                    // ✅ PREVENT REPEATED ANSWERS
                    if (selected != last_response)
                    {
                        answers_found.Add(selected);
                        last_response = selected;
                    }
                }
            }

            if (found && answers_found.Count > 0)
            {
                foreach (string ans in answers_found)
                {
                    message += ans + "\n";
                }

                chatHelper.DisplayMessage("ChatBot", message.TrimEnd('\n'));
            }
            else
            {
                string[] fallbackMessages =
                {
            "I'm sorry, I don't understand that.",
            "Try asking about cybersecurity topics.",
            "I couldn't find an answer for that.",
            "Please ask something related to IT or security."
        };

                Random random = new Random();
                chatHelper.DisplayMessage("ChatBot",
                    fallbackMessages[random.Next(fallbackMessages.Length)]);
            }
        }
    }
}