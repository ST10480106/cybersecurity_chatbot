using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace demo
{
    public class user_name
    {


        public string submit_name(TextBox user_name, ListView chats)
        {
            //temp variables
            string filename = "user_names.txt";

            //check if the filename exists or not , then auto create
            if (!File.Exists(filename))
            {
                File.AppendAllText(filename, "auto_create\n");
            }

            //Get username and remove spaces
            string name = user_name.Text.Trim();

            //Check for empty username
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your name.",
                                "Invalid Name",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);

                return "";
            }

            bool found = check_name(name);

            //Show the user's name in the chat (green)
            error_method(name, "Joined the chat.", chats);

            if (!found)
            {
                //Save new user
                File.AppendAllText(filename, name + Environment.NewLine);

                //Welcome new user
                error_method("ChatBot",
                    "Hey " + name + ", welcome to AI Cybersecurity.",
                    chats);
            }
            else
            {
                //Welcome returning user
                error_method("ChatBot",
                    "Hey " + name + ", welcome back! How can I help you today?",
                    chats);
            }

            return name;
        }



        //method to check name of the user
        private Boolean check_name(string name)
        {
            string filename = "user_names.txt";

            if (!File.Exists(filename))
                return false;

            string[] names = File.ReadAllLines(filename);

            foreach (string name_found in names)
            {
                if (name_found.Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
        //end check method



        //error method
        private void error_method(string name, string message, ListView chats)
        {//star of error mehtod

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

        }//end of error method




    }


}