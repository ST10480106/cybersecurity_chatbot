using System.Collections.Generic;

namespace demo
{
    public class Quiz_Question_Load
    {
        // Populates the provided questions list with predefined quiz questions and answers
        public void autoLoadQuiz(ref List<Question_in_quiz> questions)
        {
            // Initialize the list with cybersecurity questions: 12 multiple-choice + 3 true/false = 15 total
            questions = new List<Question_in_quiz>()
            {
                // --- MULTIPLE CHOICE QUESTIONS (original 10, now with Explanation added) ---

                new Question_in_quiz
                {
                    Text = "What is phishing?",
                    correctAnswer = "Tricking to steal data",
                    wrongAnswer = new List<string>{ "Data backup", "Safe login", "Password tips" },
                    // Explanation shown after the user answers this question
                    Explanation = "Phishing is a cyberattack where criminals trick users into revealing personal data through fake emails or websites."
                },
                new Question_in_quiz
                {
                    Text = "What is password safety?",
                    correctAnswer = "Unique & strong passwords",
                    wrongAnswer = new List<string>{ "Share with friends", "Short passwords", "Common words" },
                    Explanation = "Using unique, strong passwords for each account reduces the risk of multiple accounts being compromised at once."
                },
                new Question_in_quiz
                {
                    Text = "What is safe browsing?",
                    correctAnswer = "Use trusted sites",
                    wrongAnswer = new List<string>{ "Click all links", "Visit unknown pages", "Enable pop-ups" },
                    Explanation = "Safe browsing means sticking to trusted, verified websites and avoiding suspicious or unknown links."
                },
                new Question_in_quiz
                {
                    Text = "Phishing email sign?",
                    correctAnswer = "Urgent or strange links",
                    wrongAnswer = new List<string>{ "Good grammar", "Known sender", "Unsubscribe button" },
                    Explanation = "Phishing emails create urgency and include suspicious or mismatched links designed to trick you into clicking."
                },
                new Question_in_quiz
                {
                    Text = "Strong password example?",
                    correctAnswer = "P@55w0rD!#987",
                    wrongAnswer = new List<string>{ "Password123", "qwerty2024", "123456789" },
                    Explanation = "A strong password mixes uppercase, lowercase, numbers, and special characters to make it very hard to crack."
                },
                new Question_in_quiz
                {
                    Text = "When to update password?",
                    correctAnswer = "Every 3-6 months",
                    wrongAnswer = new List<string>{ "Yearly", "Never", "Only if hacked" },
                    Explanation = "Regular password updates every 3-6 months reduce the window of opportunity for attackers to misuse stolen credentials."
                },
                new Question_in_quiz
                {
                    Text = "Risk of reused passwords?",
                    correctAnswer = "One hack = all at risk",
                    wrongAnswer = new List<string>{ "Typing delay", "Site error", "No effect" },
                    Explanation = "If one site is breached and you reuse passwords, attackers can access every account sharing that same password."
                },
                new Question_in_quiz
                {
                    Text = "Unsafe site sign?",
                    correctAnswer = "Typos & pop-ups",
                    wrongAnswer = new List<string>{ "HTTPS shown", "Fast load", "No ads" },
                    Explanation = "Unsafe websites often have spelling errors, excessive pop-ups, and may lack HTTPS in their browser address bar."
                },
                new Question_in_quiz
                {
                    Text = "Safe on public Wi-Fi?",
                    correctAnswer = "Use VPN / avoid private info",
                    wrongAnswer = new List<string>{ "Bank online", "File share", "Shop online" },
                    Explanation = "Public Wi-Fi is unencrypted. Using a VPN or avoiding sensitive tasks protects your data from eavesdroppers."
                },
                new Question_in_quiz
                {
                    Text = "Flagged site action?",
                    correctAnswer = "Leave right away",
                    wrongAnswer = new List<string>{ "Ignore it", "Refresh page", "Click through" },
                    Explanation = "Browser security warnings exist for good reason. Leaving immediately protects you from malware or data theft."
                },

                // --- NEW MULTIPLE CHOICE QUESTIONS (2 added to reach 12 MC total) ---

                new Question_in_quiz
                {
                    Text = "What does 2FA stand for?",
                    correctAnswer = "Two-Factor Authentication",
                    wrongAnswer = new List<string>{ "Two-File Access", "Twice Fast App", "Two-Form Approval" },
                    // Explanation for what 2FA means and why it matters
                    Explanation = "2FA (Two-Factor Authentication) adds a second verification step beyond your password, making accounts much harder to breach."
                },
                new Question_in_quiz
                {
                    Text = "What is social engineering?",
                    correctAnswer = "Manipulating people to reveal info",
                    wrongAnswer = new List<string>{ "Building social apps", "Network engineering", "Coding social media" },
                    Explanation = "Social engineering exploits human psychology rather than technical flaws to gain unauthorised access to systems or data."
                },

                // --- TRUE / FALSE QUESTIONS (3 new questions, IsTrueFalse = true) ---

                new Question_in_quiz
                {
                    Text = "True or False: You should always click links in emails from unknown senders.",
                    correctAnswer = "False",
                    // Only one wrong answer needed for True/False format
                    wrongAnswer = new List<string>{ "True" },
                    Explanation = "False! Clicking links from unknown senders is a major cause of phishing attacks and malware infections.",
                    IsTrueFalse = true
                },
                new Question_in_quiz
                {
                    Text = "True or False: Using the same password for all accounts is safe if it is very long.",
                    correctAnswer = "False",
                    wrongAnswer = new List<string>{ "True" },
                    Explanation = "False! Even a long reused password means one data breach can expose every account that shares it.",
                    IsTrueFalse = true
                },
                new Question_in_quiz
                {
                    Text = "True or False: HTTPS in a website URL means the connection is encrypted.",
                    correctAnswer = "True",
                    wrongAnswer = new List<string>{ "False" },
                    Explanation = "True! HTTPS uses SSL/TLS encryption to protect data travelling between your browser and the web server.",
                    IsTrueFalse = true
                },
            };
        }
    }
}