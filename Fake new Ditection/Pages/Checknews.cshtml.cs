using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
using System.Text.RegularExpressions;

namespace Fake_new_Detection.Pages
{
    public class CheckNewsModel : PageModel
    {
        [BindProperty]
        public string NewsContent { get; set; }

        public string Result { get; set; }

        public void OnPost()
        {
            if (string.IsNullOrWhiteSpace(NewsContent))
            {
                Result = "⚠ Please enter news content.";
                return;
            }

            int fakeScore = 0;
            int realScore = 0;

            string text = NewsContent.Trim();

            // 1️⃣ Length check (MOST IMPORTANT)
            if (text.Length >= 120)
                realScore += 3;
            else if (text.Length < 50)
                fakeScore += 3;

            // 2️⃣ Sentence structure
            int sentenceCount = Regex.Matches(text, @"[.!?]").Count;
            if (sentenceCount >= 3)
                realScore += 3;
            else
                fakeScore += 1;

            // 3️⃣ Capital letter abuse
            int capsCount = text.Count(char.IsUpper);
            double capsRatio = (double)capsCount / text.Length;

            if (capsRatio > 0.35)
                fakeScore += 3;
            else
                realScore += 2;

            // 4️⃣ Excessive excitement
            int exclamations = text.Count(c => c == '!');
            if (exclamations >= 4)
                fakeScore += 2;
            else
                realScore += 1;

            // 5️⃣ Word count realism
            int wordCount = text.Split(' ').Length;
            if (wordCount >= 70)
                realScore += 3;
            else if (wordCount < 25)
                fakeScore += 2;

            // 🔥 FINAL DECISION (BALANCED)
            if (realScore >= fakeScore + 4)
            {
                Result = "✅ This news looks REAL (well-structured & informative)";
            }
            else if (fakeScore >= realScore + 4)
            {
                Result = "❌ This news is FAKE (misleading or exaggerated)";
            }
            else
            {
                Result = "⚠ This news is SUSPICIOUS (needs verification)";
            }
        }
    }
}