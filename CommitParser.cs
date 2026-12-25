static class CommitParser
{
    // Условие: README.md, пункт 1.
    public static Commit? ParseLine(string line)
    {
        // Не больше 3 частей: остальные | остаются в сообщении
        string[] parts = line.Split('|', 3);
        if (parts.Length < 3)
            return null;

        string[] dateTime = parts[1].Split(' ');
        if (dateTime.Length != 2)
            return null;

        string hourText = dateTime[1].Split(':')[0];
        if (!int.TryParse(hourText, out int hour) || hour < 0 || hour > 23)
            return null;

        return new Commit(parts[0], dateTime[0], hour, parts[2]);
    }
}
