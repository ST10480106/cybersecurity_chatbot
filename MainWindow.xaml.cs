using demo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace demo
{//start of namespace

    public partial class MainWindow : Window
    {//start of class


        //creating an instance for the class Array
        public ArrayList reply = new ArrayList();
        public ArrayList ignore = new ArrayList();
        user_name check_name = new user_name();

        // variables
        string username = string.Empty;
        string pre_question = string.Empty;
        int counting = 0;


        //creating a class training with an object name train_ai
        training train_ai = new training();


        //for the tasks class with database to add task for reminder
        //create an instance for the class tasks
        //with an object name manage_tasks
        tasks manage_tasks = new tasks();
        //global variable to hold the task details
        string task_name, task_description, task_dueDate, task_status = string.Empty;


        // Counter for tracking how many times the user has interacted (used for reminders)
        int count_interest = 0;

        // Tracks the current quiz question index
        int currentQuestionIndex = 0;

        // Holds the user's current quiz score
        int score = 0;

        // Stores the user's currently selected answer
        string selectedAnswer = null;

        // Stores the list of answer buttons for the current quiz question
        List<Button> answerButtons;

        // Holds the entire list of quiz questions
        List<Question_in_quiz> questions;

        // Handles loading quiz questions from storage or file
        Quiz_Question_Load load_Quiz = new Quiz_Question_Load();



        public MainWindow()
        {
            InitializeComponent();


            //store answers
            new respond(reply, ignore) { };

            //train NLP on the run
            train_ai.Train();
            manage_tasks.CreateTableIfNotExists();
            //creating an instance for the class voice_greeting
            //with an object name greet
            voice_greeting greet = new voice_greeting();

            //call the voice method
            greet.greet();

            // Dynamically add all buttons to the UI (custom logic)
            addAllButtons();

            // Load quiz questions automatically into the 'questions' list
            load_Quiz.autoLoadQuiz(ref questions);

            // Load questions into the UI for display or interaction
            loadQuestions();

        }


        // Switch to the Chats page
        private void chatting(object sender, RoutedEventArgs e)
        {
            // Show chats page and hide all others
            chat_page.Visibility = Visibility.Visible;
            HistoryPage.Visibility = Visibility.Hidden;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Hidden;
        }

        // Switch to the Reminders page
        private void reminders(object sender, RoutedEventArgs e)
        {
            // Show reminders page and hide all others
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Collapsed;
            reminderPage.Visibility = Visibility.Visible;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Hidden;

            //call the auto load task method, to show all the tasks
            autoLoad_task();
        }

        // Switch to the History page
        private void history(object sender, RoutedEventArgs e)
        {
            // Show history page and hide all others
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Visible;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Hidden;
        }

        // Switch to the Activity Log page
        private void activity(object sender, RoutedEventArgs e)
        {
            // Show log page and hide all others
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Hidden;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Visible;
            gamePage.Visibility = Visibility.Hidden;

            // Scroll to the latest activity log entry
        }

        // Switch to the Game page
        private void game(object sender, RoutedEventArgs e)
        {
            // Show game page and hide all others
            chat_page.Visibility = Visibility.Hidden;
            HistoryPage.Visibility = Visibility.Hidden;
            reminderPage.Visibility = Visibility.Hidden;
            LogPage.Visibility = Visibility.Hidden;
            gamePage.Visibility = Visibility.Visible;

            // Log that the user has opened the quiz game  [TASK 4 – log quiz start]
            AddToLog("Quiz started by " + username);
        }

        // Exit the application
        private void exit(object sender, RoutedEventArgs e)
        {
            // Terminate the application immediately
            System.Environment.Exit(0);
        }


        //method to add all the buttons
        private void addAllButtons()
        {

            answerButtons = new List<Button> {
                optionButtonOne,
                optionButtonTwo,
                optionButtonThree,
                optionButtonFour
            };

        }//end of code

        //reset buttons background
        private void buttonReset()
        {
            //reseting the background color of the button when clicked
            foreach (Button clickButton in answerButtons)
            {
                //resetting the background color of the button
                clickButton.ClearValue(Button.BackgroundProperty);
                clickButton.Background = System.Windows.Media.Brushes.Gray;
            }
        }

        //creating a method to load the questions
        private void loadQuestions()
        {
            try  // try-catch added to handle any unexpected index or UI errors
            {
                //checking if the user has completed the quiz
                if (currentQuestionIndex >= questions.Count)
                {
                    // Calculate the maximum possible score for this quiz
                    int maxScore = questions.Count * 5;

                    // Choose feedback message based on how well the user scored  [TASK 2 – score-based feedback]
                    string finalFeedback;
                    if (score >= maxScore * 0.8)
                        finalFeedback = "Great job! You're a cybersecurity pro! 🏆";
                    else if (score >= maxScore * 0.5)
                        finalFeedback = "Good effort! Keep practising to sharpen your cybersecurity skills!";
                    else
                        finalFeedback = "Keep learning to stay safe online! Practice makes perfect. 📚";

                    // Log the quiz completion with the final score  [TASK 4 – log quiz completion]
                    AddToLog("Quiz completed - Score: " + score + "/" + maxScore);

                    // Display the quiz result with personalised feedback
                    MessageBox.Show(
                        "You've completed the quiz!\n\nYour Score: " + score + "/" + maxScore + "\n\n" + finalFeedback,
                        "Quiz Complete"
                    );

                    // Reset quiz state so it can be played again
                    currentQuestionIndex = 0;
                    score = 0;
                    selectedAnswer = null;
                    loadQuestions();
                    return;
                }

                //get the question
                var foundQuestion = questions[currentQuestionIndex];
                question_asked.Text = foundQuestion.Text;

                //setting up the score
                score_count.Text = "score.." + "\n" + score;

                //resetting the selected answer
                selectedAnswer = null;

                //resetting the buttons
                buttonReset();

                // Show or hide buttons based on question type  [TASK 2 – True/False support]
                if (foundQuestion.IsTrueFalse)
                {
                    // True/False only needs 2 buttons – hide the other two
                    optionButtonThree.Visibility = Visibility.Hidden;
                    optionButtonFour.Visibility = Visibility.Hidden;
                }
                else
                {
                    // Multiple-choice shows all 4 buttons
                    optionButtonThree.Visibility = Visibility.Visible;
                    optionButtonFour.Visibility = Visibility.Visible;
                }

                //randomizing answers
                List<string> allAnswers = new List<string>(foundQuestion.wrongAnswer);
                allAnswers.Add(foundQuestion.correctAnswer);

                //creating an instance for the randomize class
                Random getIndex = new Random();
                for (int count = 0; count < allAnswers.Count; count++)
                {
                    int found_index = getIndex.Next(count, allAnswers.Count);
                    (allAnswers[count], allAnswers[found_index]) = (allAnswers[found_index], allAnswers[count]);
                }

                // Assign answers to buttons – use Math.Min so T/F questions don't cause an index-out-of-range
                for (int count = 0; count < Math.Min(answerButtons.Count, allAnswers.Count); count++)
                {
                    answerButtons[count].Content = allAnswers[count];
                }

            }
            catch (Exception ex)
            {
                // Show a message if the question could not be loaded
                MessageBox.Show("Error loading question: " + ex.Message);
            }
        }//end of code



        //quiz game code

        private void optionSelected(object sender, RoutedEventArgs e)
        {
            //calling the button reset method
            buttonReset();
            Button clickButton = sender as Button;
            clickButton.Background = System.Windows.Media.Brushes.Green;
            selectedAnswer = clickButton.Content.ToString();
        }

        private void answerButton(object sender, RoutedEventArgs e)
        {
            try  // try-catch added to handle any unexpected errors during answer checking
            {
                // Fixed: use IsNullOrEmpty to correctly catch both null and empty string  [BUG FIX]
                if (string.IsNullOrEmpty(selectedAnswer))
                {
                    //display message
                    MessageBox.Show("Please select an answer!");
                    return;
                }

                // Get the current question so we can access the explanation  [TASK 2 – per-answer feedback]
                var currentQ = questions[currentQuestionIndex];

                if (selectedAnswer == currentQ.correctAnswer)
                {
                    score += 5;
                    // Show correct feedback with a brief explanation of the concept
                    MessageBox.Show(
                        "Correct!\n\n" + currentQ.Explanation,
                        "Quiz Feedback - Correct"
                    );
                }
                else
                {
                    // Show wrong feedback with the correct answer and an explanation
                    MessageBox.Show(
                        "Wrong! The correct answer was: " + currentQ.correctAnswer + "\n\n" + currentQ.Explanation,
                        "Quiz Feedback - Incorrect"
                    );
                }

                currentQuestionIndex++;
                loadQuestions();

            }
            catch (Exception ex)
            {
                // Handle any unexpected errors that occur while checking the answer
                MessageBox.Show("Error checking answer: " + ex.Message);
            }
        }//end of quiz


        //proceed event handler
        private void proceed(object sender, RoutedEventArgs e)
        {
            //Hide home page grid and set Username grid visible
            home_grid.Visibility = Visibility.Hidden;
            username_grid.Visibility = Visibility.Visible;
        }


        //submit name event handler
        private void submit_name(object sender, RoutedEventArgs e)
        {
            //check the user name from memory recall
            username = check_name.submit_name(usernames_input, chats);

            //Hide username page grid and set chats grid visible
            username_grid.Visibility = Visibility.Hidden;
            MainPage.Visibility = Visibility.Visible;
        }


        // Handles double-clicking on an item in the reminder list
        private void remind_append_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            try  // try-catch added to handle null selection or DB errors
            {
                //get the selected value
                string get_selected_value = view_tasks.SelectedValue.ToString();

                //get the id using sub string , from 0 to 1
                string get_id = get_selected_value.Substring(0, 1);
                //then cast the string get_id to an int
                int id = int.Parse(get_id);

                //check if the selected task end with "done", then delete if ends with done
                if (get_selected_value.ToLower().EndsWith("done"))
                {//start of if

                    //if done then delete the task
                    manage_tasks.delete_task(id);

                    // Log the task deletion action  [TASK 4 – log task deleted]
                    AddToLog("Task deleted - ID: " + id);

                }//end of if
                else
                {//start of else
                    //mark it done since it is ending with pending not "DONE"
                    manage_tasks.update_taskStatus(id);

                    // Log the task being marked as completed  [TASK 4 – log task completed]
                    AddToLog("Task marked as completed - ID: " + id);

                }//end of else

                //recall the auto load method
                autoLoad_task();
            }
            catch (Exception ex)
            {
                // Handle errors from an invalid selection or a failed DB operation
                MessageBox.Show("Error updating task: " + ex.Message);
            }
        }


        //method to auto load the Tasks of a user
        private void autoLoad_task()
        {
            //clear the ListView first
            view_tasks.Items.Clear();

            //use the object name manage_task
            manage_tasks.load_tasks(view_tasks);
        }


        //send event handler
        private void send(object sender, RoutedEventArgs e)
        {
            // Get the question from the design
            string rawQuestion = question.Text.ToString();

            if (string.IsNullOrWhiteSpace(rawQuestion))
            {
                error_method("ChatBot", "Please enter a question.");
                return;
            }

            // Remove special characters and clean the question
            string questions = RemoveSpecialCharacters(rawQuestion);

            // Show what the user typed
            error_method(username, rawQuestion);

            //ai chats and auto_show_interest
            auto_show_interest();
            ai_check(questions);
        }

        //end for the username submit


        //start of ai_chat method
        private void ai_check(string questions)
        {
            try  // try-catch wraps the entire method to handle any processing errors
            {

                // ---------------------------------------------------------------
                // NLP NORMALIZATION – map varied user phrasings to standard commands
                // This runs first so the existing command checks below still work
                // ---------------------------------------------------------------
                string lowerQ = questions.ToLower().Trim();

                // Normalize "add a task / create a task / create task / add new task" → "add task"
                string[] taskPhrases = { "add a task", "create a task", "create task", "add new task" };
                foreach (string phrase in taskPhrases)
                {
                    if (lowerQ.StartsWith(phrase))
                    {
                        // Replace the varied phrase with the standard "add task" prefix
                        questions = "add task" + questions.Substring(phrase.Length);
                        lowerQ = questions.ToLower();
                        break;
                    }
                }

                // Normalize "set a reminder for X / add a reminder for X" → "add task X"
                if (lowerQ.StartsWith("set a reminder for") || lowerQ.StartsWith("add a reminder for"))
                {
                    int forIdx = lowerQ.IndexOf(" for ") + 5;
                    questions = "add task " + questions.Substring(forIdx);
                    lowerQ = questions.ToLower();
                }

                // Normalize "remind me to X" → "add task X"
                if (lowerQ.StartsWith("remind me to "))
                {
                    questions = "add task " + questions.Substring(13);
                    lowerQ = questions.ToLower();
                }
                else if (lowerQ.StartsWith("can you remind me to "))
                {
                    // Handle the polite form of the request as well
                    questions = "add task " + questions.Substring(21);
                    lowerQ = questions.ToLower();
                }
                // ---------------------------------------------------------------
                // END NLP NORMALIZATION
                // ---------------------------------------------------------------


                // Check for activity log commands typed in the chat  [TASK 4 – show log in chat]
                if (lowerQ.Contains("show activity log") ||
                    lowerQ.Contains("what have you done") ||
                    lowerQ.Contains("activity log"))
                {
                    // Display the log as a chat message and stop further processing
                    showActivityLog();
                    question.Clear();
                    return;
                }


                // Check if user entered anything meaningful
                if (string.IsNullOrWhiteSpace(questions))
                {
                    error_method("ChatBot", "Please enter a valid question.");
                    question.Clear();
                    return;
                }

                // Check if the question contains only special characters or empty after cleaning
                if (questions.Length == 0 || string.IsNullOrWhiteSpace(questions))
                {
                    error_method("ChatBot", "I couldn't understand that.");
                    question.Clear();
                    return;
                }


                // Variables for processing
                string[] words = questions.ToLower().Split(new char[] { ' ', ',', '.', '?', '!', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);
                bool found = false;
                string message = string.Empty;
                Random indexer = new Random();
                List<string> per_word = new List<string>();
                List<string> answers_found = new List<string>();


                if (questions.ToLower().StartsWith("add task"))
                {//start of if add task

                    //add the task to the listview as part of the chats
                    message += "Great your task is added, would you like a reminder?\n and also ";

                    //then filter to get task name
                    task_name = questions.Replace("add task", "");

                    // Log that a new task was initiated  [TASK 4 – log task action]
                    AddToLog("Task initiated: '" + task_name.Trim() + "' (awaiting reminder)");

                }//end of if checking task add or add task


                //check if the user want to set a reminder
                if (questions.ToLower().StartsWith("yes, remind me in") || questions.ToLower().StartsWith("yes remind me in"))
                {//start of the reminder if

                    //replace the yes, remind me in
                    string reminder = questions.Replace("yes, remind me in", "");

                    //then get the number inside the reminder variable
                    string days_number = Regex.Replace(reminder, @"[^0-9]", "");

                    //cast the days_number to an int
                    int days = int.Parse(days_number);

                    //add the days the user chose to do the task to the current date
                    DateTime user_reminder = DateTime.Now.AddDays(days);

                    //format the date how it should be
                    //Like  06-07-2026 or Jun 15 2026
                    string format_date = user_reminder.ToString("MMMM dd yyyy");
                    //assign the format date with task_dueDate and status
                    task_dueDate = format_date;
                    task_status = "pending";

                    //call the insert method to store the task
                    error_method("ChatBot: ", "good , i will remind you in " + days + " days, on the " + format_date + "\n, to view your task click on view tasks");
                    manage_tasks.insert_task(task_name, task_description, task_dueDate, task_status);

                    // Log the reminder being saved with the due date  [TASK 4 – log reminder set]
                    AddToLog("Reminder set: '" + task_name.Trim() + "' due on " + format_date);

                    return;

                }//end of the reminder if


                // Process each word
                foreach (string word in words)
                {
                    // Skip very short words or ignored words
                    if (word.Length < 3 || ignore.Contains(word.ToLower()))
                        continue;

                    per_word.Clear();


                    //start of interests


                    if (word.Contains("interested"))
                    {
                        string store_interests = string.Empty;
                        bool found_interest = false;

                        HashSet<string> currentInterests = new HashSet<string>();

                        foreach (string interest in words)
                        {
                            // CLEAN INPUT
                            string clean = interest.ToLower().Trim();
                            clean = Regex.Replace(clean, @"[^a-zA-Z0-9\s]", "");

                            // FILTER NOISE WORDS
                            if (!ignore.Contains(clean) && clean != "interested" && clean != "and" && clean != "in" && clean.Length >= 3)
                            {
                                found_interest = true;
                                currentInterests.Add(clean);
                            }
                        }


                        // prepare interests
                        store_interests = string.Join(", ", currentInterests);

                        if (found_interest && !string.IsNullOrWhiteSpace(store_interests))
                        {
                            string filename = "interested_topic.txt";
                            bool userFound = false;

                            if (File.Exists(filename))
                            {
                                string[] lines = File.ReadAllLines(filename);

                                for (int i = 0; i < lines.Length; i++)
                                {
                                    if (lines[i].StartsWith(username))
                                    {
                                        userFound = true;

                                        //get all the interests
                                        string existing = lines[i].Replace(username + " interested in:", "").ToLower();

                                        HashSet<string> existingSet = new HashSet<string>(existing.Split(',').Select(x => x.Trim()).Where(x => x != ""));

                                        // remove duplicates
                                        foreach (string item in currentInterests)
                                        {
                                            existingSet.Add(item);
                                        }

                                        string finalList = string.Join(", ", existingSet);

                                        lines[i] = username + " interested in: " + finalList;
                                        File.WriteAllLines(filename, lines);

                                        message += "great, i added " + store_interests + " to your interests and ";
                                        break;
                                    }
                                }
                            }

                            if (!userFound)
                            {
                                File.AppendAllText(
                                    filename,
                                    username + " interested in: " + store_interests + "\n"
                                );

                                message += "great, i will remember that you are interested in " + store_interests + " and ";
                            }
                        }
                        else
                        {
                            message += "Please specify what you're interested in (e.g., 'I am interested in cybersecurity')";
                        }
                    }


                    //end of interests


                    // Search for matching answers
                    bool wordFound = false;
                    foreach (string answer in reply)
                    {
                        if (answer.ToLower().Contains(word))
                        {
                            wordFound = true;
                            per_word.Add(answer);
                        }
                    }

                    if (wordFound && per_word.Count > 0)
                    {
                        found = true;
                        int indexing = indexer.Next(0, per_word.Count);
                        answers_found.Add(per_word[indexing]);
                    }
                }

                // Show responses or error message
                if (found && answers_found.Count > 0)
                {
                    // Remove duplicate answers
                    answers_found = answers_found.Distinct().ToList();

                    foreach (string per_answer in answers_found)
                    {
                        message += per_answer + "\n";
                        task_description += per_answer + " ";
                    }
                    //task_description = message.TrimEnd('\n');
                    error_method("ChatBot", message.TrimEnd('\n'));

                    chats.ScrollIntoView(chats.Items[chats.Items.Count - 1]);
                }
                else
                {
                    string response = train_ai.CheckAndLearn(questions);

                    // Log when the NLP model handles an unrecognised input  [TASK 4 – log NLP interaction]
                    AddToLog("NLP response for: '" + questions.Substring(0, Math.Min(30, questions.Length)) + "'");

                    // It will learn from unknown questions
                    string unknownResponse = train_ai.CheckAndLearn(questions);
                    //display error message for message not found

                    error_method("ChatBot", unknownResponse);
                }

                // Clear the input box
                question.Clear();

            }
            catch (Exception ex)
            {
                // Catch any unexpected error during chat processing and inform the user
                error_method("ChatBot", "Sorry, something went wrong processing your message. Please try again.");
                System.Diagnostics.Debug.WriteLine("ai_check error: " + ex.Message);
                question.Clear();
            }

        }

        //end of ai_chat method


        //method to remove special characters
        private string RemoveSpecialCharacters(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            StringBuilder sanitized = new StringBuilder();

            foreach (char c in input)
            {
                // Keep letters, numbers, spaces, and basic punctuation
                if (char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '\'' || c == '-')
                {
                    sanitized.Append(c);
                }
                else
                {
                    // Replace other special characters with space
                    sanitized.Append(' ');
                }
            }

            // Clean up extra spaces and trim
            string result = sanitized.ToString();
            result = System.Text.RegularExpressions.Regex.Replace(result, @"\s+", " ").Trim();

            return result;
        }

        //end of method to remove special characters


        //method count to show interests randomly
        private void auto_show_interest()
        {
            //check if three times
            if (counting == 3)
            {
                //read the user's interests from file
                string filename = "interested_topic.txt";

                if (File.Exists(filename))
                {
                    string[] lines = File.ReadAllLines(filename);

                    //find the user's line
                    foreach (string line in lines)
                    {
                        if (line.StartsWith(username))
                        {
                            //get the interests part
                            int colonIndex = line.IndexOf("interested in:");
                            if (colonIndex >= 0)
                            {
                                string interests = line.Substring(colonIndex + 14).Trim();

                                //show reminder of interests
                                error_method("ChatBot", "Just a reminder, you are interested in " + interests + " and ");
                                ai_check(interests);
                                break;
                            }
                        }
                    }
                }

                //reset counting
                counting = 0;
            }
            else
            {
                //incrementing
                counting += 1;
            }
        }
        //end of count interest method


        // ---------------------------------------------------------------
        // TASK 4 – ACTIVITY LOG METHODS
        // ---------------------------------------------------------------

        // Adds a timestamped entry to the Activity Log ListView
        private void AddToLog(string action)
        {
            try  // try-catch so a log error never interrupts the user experience
            {
                // Build the log entry with a readable timestamp
                string timestamp = DateTime.Now.ToString("MMM dd yyyy HH:mm");
                string entry = "[" + timestamp + "] " + action;

                // Add the new entry to the log ListView on the Activity Log page
                log_append.Items.Add(entry);

                // Keep only the last 10 entries so the log stays concise
                while (log_append.Items.Count > 10)
                    log_append.Items.RemoveAt(0);
            }
            catch (Exception ex)
            {
                // Silently record any error – we never want the log to crash the app
                System.Diagnostics.Debug.WriteLine("AddToLog error: " + ex.Message);
            }
        }

        // Displays the contents of the Activity Log inside the chat window
        private void showActivityLog()
        {
            // If no actions have been logged yet, tell the user
            if (log_append.Items.Count == 0)
            {
                error_method("ChatBot", "No recent activities recorded yet. Try adding a task or playing the quiz!");
                return;
            }

            // Build a numbered list of all log entries
            string summary = "Here's a summary of recent actions:\n";
            int count = 1;
            foreach (var item in log_append.Items)
            {
                summary += count + ". " + item.ToString() + "\n";
                count++;
            }

            // Display the full summary as a chatbot message
            error_method("ChatBot", summary.TrimEnd('\n'));
        }

        // ---------------------------------------------------------------
        // END TASK 4 – ACTIVITY LOG METHODS
        // ---------------------------------------------------------------


        // Updated error method with better formatting
        private void error_method(string name, string message)
        {
            // Create a border for chats
            Border messageBorder = new Border
            {
                Margin = new Thickness(0, 2, 0, 2),
                Padding = new Thickness(5, 3, 5, 3),
                CornerRadius = new CornerRadius(5)
            };

            // Set different background for user vs bot
            if (name.ToLower().Contains("chatbot") || name.ToLower().Contains("chat"))
            {// Light blue
                messageBorder.Background = new SolidColorBrush(Color.FromRgb(240, 248, 255));
                messageBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(173, 216, 230));
            }
            else
            {    // Light gray
                messageBorder.Background = new SolidColorBrush(Color.FromRgb(245, 245, 245));
                messageBorder.BorderBrush = new SolidColorBrush(Color.FromRgb(211, 211, 211));
            }
            messageBorder.BorderThickness = new Thickness(1);

            TextBlock messageText = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(2)
            };

            // Set color based on sender
            Brush nameColor = (name.ToLower().Contains("chatbot") || name.ToLower().Contains("chat")) ?
                              Brushes.DarkBlue : Brushes.DarkGreen;

            Brush messageColor = Brushes.Black;

            messageText.Inlines.Add(new Run
            {
                Text = name + ": ",
                Foreground = nameColor,
                FontWeight = FontWeights.Bold
            });

            messageText.Inlines.Add(new Run
            {
                Text = message,
                Foreground = messageColor
            });

            messageBorder.Child = messageText;
            chats.Items.Add(messageBorder);

            chats.ScrollIntoView(chats.Items[chats.Items.Count - 1]);
        }//end of error method


    }//end of class
}//end of namespace
