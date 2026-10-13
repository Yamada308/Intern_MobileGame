using UnityEngine;

// ランクに合うコメントを1つ選ぶだけ担当
public static class RankCommentPicker
{
    public static string Pick(string rank, RankSettings settings)
    {
        if (settings.comments == null)
        {
            return "";
        }

        for (int i = 0; i < settings.comments.Length; i++)
        {
            RankCommentEntry entry = settings.comments[i];
            if (entry.rank != rank)
            {
                continue;
            }
            if (entry.messages == null || entry.messages.Length == 0)
            {
                return "";
            }
            int index = Random.Range(0, entry.messages.Length);
            return entry.messages[index];
        }
        return "";
    }
}
