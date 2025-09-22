using UnityEngine;



public class GameConfig
{
    public enum User
    {
        Player,
        Enemy,
        Other
    }
}


public enum LogLevel
{
    Info,
    Warn,
    Error
}
public class LogConfig
{
    //ログ全体の使用
    private static bool useDebugLog = true;
    //UI関連のログ使用
    private static bool useModelDebugLog = true;
    //infoログの使用
    private static bool useInfoLog = true;
    //Warningログの使用
    private static bool useWarningLog = true;
    //Errorログの使用
    private static bool useErrorLog = true;

    /// <summary>
    /// UI関連のログ表示判断
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public static bool UseUIDebugLog(LogLevel level = LogLevel.Info)
    {
        return useModelDebugLog&&UseLogLevel(level);
    }

    /// <summary>
    /// ログレベル判断
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public static bool UseLogLevel(LogLevel level)
    {
        switch (level)
        {
            case LogLevel.Info:
                return useInfoLog&&useDebugLog;
            case LogLevel.Warn:
                return useWarningLog && useDebugLog;
            case LogLevel.Error:
                return useErrorLog && useDebugLog;
            default:
                return true;
        }
    }
}
