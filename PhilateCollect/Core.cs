namespace PhilateCollect
{
    public class Core
    {
        public static long ConvertDateTimeToLong(DateTime Value)
        {
            return Convert.ToInt64(string.Format("{0:0000}{1:00}{2:00}{3:00}{4:00}{5:00}", Value.Year, Value.Month, Value.Day, Value.Hour, Value.Minute, Value.Second));
        }
    }
}
