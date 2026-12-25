static class CommitStats
{
    // Условие: README.md, пункт 3.
    public static Dictionary<string, int> ByAuthor(List<Commit> commits)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (Commit commit in commits)
        {
            if (counts.ContainsKey(commit.Author))
                counts[commit.Author]++;
            else
                counts[commit.Author] = 1;
        }
        return counts;
    }

    // Условие: README.md, пункт 4.
    public static int BusiestHour(List<Commit> commits)
    {
        if (commits.Count == 0)
            return -1;

        int[] counts = new int[24]; // сколько коммитов в каждый час
        foreach (Commit commit in commits)
            counts[commit.Hour]++;

        int best = 0;
        for (int hour = 1; hour < 24; hour++)
        {
            if (counts[hour] > counts[best]) // строго больше: при равенстве остаётся ранний час
                best = hour;
        }
        return best;
    }
}
