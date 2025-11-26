using UnityEngine;

namespace Antigravity.Game
{
    public static class ReviewGenerator
    {
        private static string[] prefixes = {
            "저기요, ", "사장님, ", "아니 ", "배달기사님, ", "진짜 어이가 없네. "
        };

        private static string[] complaints_spill = {
            "피자가 빈대떡이 돼서 왔는데요?",
            "마라탕 국물이 봉지에 다 쏟아졌어요.",
            "케이크가 묵사발이 났네요.",
            "두부가 순두부가 되어버렸어요.",
            "음식이 믹서기에 돌린 것 같아요."
        };

        private static string[] complaints_slow = {
            "배달 오다가 주무셨나요?",
            "다 식어서 맛이 없어요.",
            "내년 생일에 먹으라고 보낸건가요?",
            "거북이가 배달해도 이것보단 빠르겠네요."
        };

        private static string[] suffixes = {
            " 환불해주세요.",
            " 다시는 안 시킵니다.",
            " 별점 1점도 아깝네요.",
            " ㅠㅠ",
            " ;;"
        };

        public static string GenerateReview(string failReason)
        {
            string prefix = prefixes[Random.Range(0, prefixes.Length)];
            string body = "";
            string suffix = suffixes[Random.Range(0, suffixes.Length)];

            if (failReason.Contains("Spill") || failReason.Contains("Fell"))
            {
                body = complaints_spill[Random.Range(0, complaints_spill.Length)];
            }
            else if (failReason.Contains("Time"))
            {
                body = complaints_slow[Random.Range(0, complaints_slow.Length)];
            }
            else
            {
                body = "배달이 왜 이래요?";
            }

            return prefix + body + suffix;
        }
    }
}
