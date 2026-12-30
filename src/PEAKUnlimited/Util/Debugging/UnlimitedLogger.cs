using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BepInEx.Logging;

namespace PEAKUnlimited.Util.Debugging;

/// <summary>
/// Utility that allows for dynamic logging messages within the mod. The logger will determine if a message should be
/// logged with the console based on the messages <see cref="DebugLogType"/>. 
/// </summary>
public class UnlimitedLogger
{
    private static UnlimitedLogger _instance;
    HashSet<DebugLogType> _logTypeMap = new HashSet<DebugLogType>();

    public static UnlimitedLogger GetInstance()
    {
        if (_instance == null)
        {
            _instance = new UnlimitedLogger();
        }
        return _instance;
    }

    /// <summary>
    /// Constructor that sets the initial log types and then calls the async <see cref="SetLoggerTypes"/> method.
    /// 
    /// Developer note: Is private to ensure singleton pattern is respected. 
    /// </summary>
    private UnlimitedLogger()
    {
        _logTypeMap.Add(DebugLogType.PluginGeneralLogic);
        _logTypeMap.Add(DebugLogType.ConfigurationLogic);

        _ = SetLoggerTypes();
    }

    /// <summary>
    /// Wait for the ConfigurationHandler to exist and then read which <see cref="DebugLogType"/> messages should be
    /// logged based on configuration values.
    /// </summary>
    private async Task SetLoggerTypes()
    { 
        await Task.Run(() =>
        {
            while (Plugin.ConfigurationHandler == null) Task.Delay(1);
            
            string logTypesString = Plugin.ConfigurationHandler.VisibleLogTypes;
            string[] logTypesNames = logTypesString.Split([", "], StringSplitOptions.None);
        
            _logTypeMap.Clear();
            foreach (string logTypeName in logTypesNames)
            {
                if (Enum.TryParse<DebugLogType>(logTypeName, ignoreCase: true, out DebugLogType logType))
                {
                    _logTypeMap.Add(logType);
                }
                else
                {
                    Plugin.Logger.LogInfo($"Invalid enum name found while setting up Logger: '{logTypeName}'. Check your configuration file!");
                }
            }
        });
    }

    /// <summary>
    /// Logs a message with the Ultimate Logger with the specified Log Level and Log Type. Will only log messages to the
    /// console if the log type is set in the mod's config file.
    /// </summary>
    /// <param name="logLevel">The log level of the message</param>
    /// <param name="logType">The type of log message</param>
    /// <param name="message">The contents of the message</param>
    public void DebugMessage(LogLevel logLevel ,DebugLogType logType ,string message)
    {
        if (!_logTypeMap.Contains(logType)) return;
        Plugin.Logger.Log(logLevel, $"[{logType.ToString()}]: {message}");
    }
}