//ST10443431    Carl Hugo Liebenberg
using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberSense
{
    /// <summary>
    /// Core chatbot logic for Part 2.
    /// Handles keyword recognition, random responses, conversation memory,
    /// sentiment detection, and conversation flow.
    /// </summary>
    internal class Chatbot
    {
        //  Memory 
        private string _userName = "User";
        private string? _favouriteTopic;
        private string? _lastTopic;
        private readonly List<string> _topicsDiscussed = new();

        //  Random 
        private readonly Random _rng = new();

        //  Keyword response pools 
        private readonly Dictionary<string, List<string>> _keywordResponses = new()
        {
            ["password"] = new List<string>
            {
                "Use strong, unique passwords for every account — mix uppercase, lowercase, numbers, and symbols.",
                "Never reuse passwords across sites. If one account is breached, all reused passwords are at risk.",
                "Consider using a password manager like Bitwarden or 1Password to generate and store complex passwords.",
                "Enable two-factor authentication (2FA) alongside your password for an extra layer of security.",
                "Avoid common passwords like '123456' or 'password' — attackers try these first in brute-force attacks."
            },
            ["phishing"] = new List<string>
            {
                "Be cautious of emails asking for personal information. Scammers often disguise themselves as trusted organisations.",
                "Check the sender's actual email address, not just the display name. Fake domains are a red flag.",
                "Never click links in unsolicited emails. Go directly to the website by typing the URL yourself.",
                "Look for spelling mistakes and urgent language — phishing emails often create a false sense of urgency.",
                "When in doubt, call the company directly using a number from their official website, not from the email."
            },
            ["scam"] = new List<string>
            {
                "Scammers pressure you to act quickly. Pause, verify the source, and never send money or details to unverified contacts.",
                "If something sounds too good to be true online, it almost certainly is.",
                "South Africa has seen a surge in WhatsApp impersonation scams — verify any unusual requests from 'friends' or 'family'.",
                "Never share your OTP (one-time PIN) with anyone, even someone claiming to be from your bank.",
                "Report scams to the South African Fraud Prevention Service (SAFPS) at 0800 110 110."
            },
            ["privacy"] = new List<string>
            {
                "Review your social media privacy settings regularly and limit what strangers can see.",
                "Be mindful of what personal information you share publicly — birthdate, ID number, and phone number are goldmines for criminals.",
                "Use a VPN on public Wi-Fi to protect your data from eavesdropping.",
                "Read privacy policies before signing up for new services — at least the summary.",
                "Audit the permissions granted to apps on your phone — many request far more access than they need."
            },
            ["safe browsing"] = new List<string>
            {
                "Always check for HTTPS and a padlock icon before entering personal information on a website.",
                "Keep your browser and its extensions up to date — vulnerabilities are patched in updates.",
                "Avoid downloading software from unofficial sources. Stick to the developer's official site or trusted app stores.",
                "Use an ad blocker to reduce exposure to malvertising (malicious ads).",
                "Be cautious on public Wi-Fi — avoid accessing banking or sensitive accounts without a VPN."
            },
            ["malware"] = new List<string>
            {
                "Install reputable antivirus software and keep it updated to protect against malware.",
                "Never open email attachments from unknown senders — even PDFs and Word documents can carry malware.",
                "Ransomware can encrypt your files. Regular offline backups are your best defence.",
                "Be wary of free software bundles — they often include unwanted programs or spyware."
            },
            ["2fa"] = new List<string>
            {
                "Two-factor authentication adds a second verification step, making it much harder for attackers to access your accounts.",
                "Use an authenticator app like Google Authenticator instead of SMS-based 2FA — SIM-swap attacks can intercept SMS codes.",
                "Enable 2FA on your email account first — it's the master key to most of your other accounts."
            }
        };

        //  Sentiment responses 
        private readonly Dictionary<string, string> _sentimentResponses = new()
        {
            ["worried"] = "It's completely understandable to feel that way — cyber threats are real. You're already taking the right step by learning about them. ",
            ["scared"] = "Don't worry, awareness is your best shield. The fact that you're asking shows you care about your safety. ",
            ["frustrated"] = "I hear you — cybersecurity can feel overwhelming. Let's break it down into simple steps. ",
            ["confused"] = "No problem at all — cybersecurity has a lot of jargon. Ask me anything and I'll explain it clearly. ",
            ["curious"] = "Great curiosity! That mindset will keep you safe online. ",
            ["angry"] = "That frustration is valid. Let me help you understand what to do next. ",
            ["overwhelmed"] = "Take a breath — you don't need to learn everything at once. Start with one topic and build from there. "
        };

        //  Public API 
        public void SetUserName(string name) => _userName = name;

        /// <summary>
        /// Main method — processes user input and returns a bot response.
        /// </summary>
        public string GetResponse(string rawInput)
        {
            if (string.IsNullOrWhiteSpace(rawInput))
                return "Please type something so I can help you.";

            string input = rawInput.ToLower().Trim();

            // Greetings
            string[] greetings =
            {
                "hi",
                "hello",
                "hey",
                "good morning",
                "good afternoon",
                "good evening"
            };
            
            if (greetings.Any(g => input == g || input.StartsWith(g + " ")))
            {
                string[] greetingResponses =
                {
                    $"Hello {_userName}! How can I help you stay safe online today?",
                    $"Hey {_userName}! Need any cybersecurity tips?",
                    $"Hi {_userName}! Ask me anything about cybersecurity.",
                    $"Welcome back {_userName}! What would you like to learn about today?",
                    $"Hey there {_userName}! I'm ready to help with passwords, scams, privacy, and more."
               };

                return PickRandom(greetingResponses.ToList());
            }

            // Sentiment check
            string sentimentPrefix = DetectSentiment(input);

            // Follow-up / conversation flow
            if (IsFollowUp(input))
            {
                if (_lastTopic != null && _keywordResponses.ContainsKey(_lastTopic))
                    return sentimentPrefix + PickRandom(_keywordResponses[_lastTopic]);
                return "What topic would you like me to continue on? Try: password, phishing, scam, privacy.";
            }

            // User declares an interest — memory feature
            if (input.Contains("interested in") || input.Contains("i care about"))
            {
                foreach (var key in _keywordResponses.Keys)
                {
                    if (input.Contains(key))
                    {
                        _favouriteTopic = key;
                        return $"Got it — I'll remember that you're interested in {key}. It's a crucial part of staying safe online!";
                    }
                }
            }

            // Activity log
            if (input.Contains("activity log") || input.Contains("what have you done") || input.Contains("history"))
            {
                if (_topicsDiscussed.Count == 0)
                    return "We haven't discussed any topics yet — feel free to ask me anything!";
                var recent = _topicsDiscussed.TakeLast(5).ToList();
                return "Here's a summary of recent topics:\n" +
                       string.Join("\n", recent.Select((t, i) => $"  {i + 1}. {t}"));
            }

            // General conversation
            if (input.Contains("how are you"))
                return "I'm fully operational and ready to help you stay safe online!";

            if (input.Contains("your purpose") || input.Contains("what are you"))
                return "My purpose is to educate South African citizens about cybersecurity threats and how to avoid them.";

            if (input.Contains("what can i ask") || input.Contains("what do you know"))
                return GetHelpText();

            if (input == "help" || input == "menu")
                return GetHelpText();

            // Keyword recognition
            foreach (var key in _keywordResponses.Keys)
            {
                if (input.Contains(key))
                {
                    _lastTopic = key;
                    RecordTopic(key);
                    string response = PickRandom(_keywordResponses[key]);

                    // Personalise if it matches their favourite topic
                    if (_favouriteTopic == key)
                        response = $"As someone interested in {key}, here's something important: " + response;

                    return sentimentPrefix + response;
                }
            }

            // Default fallback
            return $"I'm not sure I understand that, {_userName}. Could you try rephrasing? Type 'help' to see what I can assist with.";
        }

        //  Private helpers 

        private string PickRandom(List<string> items) => items[_rng.Next(items.Count)];

        private static bool IsFollowUp(string input) =>
            input.Contains("tell me more") ||
            input.Contains("give me another") ||
            input.Contains("another tip") ||
            input.Contains("explain more") ||
            input.Contains("more info") ||
            input.Contains("continue");

        private string DetectSentiment(string input)
        {
            foreach (var kvp in _sentimentResponses)
                if (input.Contains(kvp.Key))
                    return kvp.Value;
            return string.Empty;
        }

        private void RecordTopic(string topic)
        {
            _topicsDiscussed.Add($"Discussed '{topic}' at {DateTime.Now:HH:mm}");
        }

        private static string GetHelpText() =>
            "Here's what you can ask me:\n" +
            "  • password, phishing, scam, privacy, safe browsing, malware, 2fa\n" +
            "  • 'how are you' · 'what is your purpose'\n" +
            "  • 'tell me more' or 'give me another tip' — continue the last topic\n" +
            "  • 'I'm interested in [topic]' — I'll remember this\n" +
            "  • 'I'm worried about scams' — I'll respond to your mood\n" +
            "  • 'activity log' — see recent topics discussed\n" +
            "  • 'help' — show this menu";
    }
}