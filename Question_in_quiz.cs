using System.Collections.Generic;

namespace demo
{//start of namespace
    public class Question_in_quiz
    {//start of class

        // The text of the quiz question
        public string Text { get; set; }

        // The correct answer to the question
        public string correctAnswer { get; set; }

        // A list of wrong answer options for the question
        public List<string> wrongAnswer { get; set; }

        // Brief explanation displayed after the user submits their answer
        public string Explanation { get; set; }

        // Marks this as a True/False question – only 2 answer buttons will be shown
        public bool IsTrueFalse { get; set; } = false;
    }//end of class
}//end of namespace