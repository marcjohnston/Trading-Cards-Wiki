namespace TradingCardsWiki.Providers.Settings
{
  /// <summary>
  /// Represents the data-type for a setting.
  /// </summary>
  public enum SettingDataTypeEnum
  {
    /// <summary>
    /// Represents that the setting has a non-nullable integer value.
    /// </summary>
    Integer = 1,

    /// <summary>
    /// Represents that the setting has an non-nullable date/time value.
    /// </summary>
    DateTime = 2,

    /// <summary>
    /// Represents that the setting has an non-nullable string value.
    /// </summary>
    String = 3,

    /// <summary>
    /// Represents that the setting has an non-nullable bit value.
    /// </summary>
    Bit = 4,

    /// <summary>
    /// Represents that the setting has an non-nullable float value.
    /// </summary>
    Float = 5,

    /// <summary>
    /// Represents that the setting has an non-nullable binary value.
    /// </summary>
    Binary = 6,

    /// <summary>
    /// Represents that the setting has a nullable integer value.
    /// </summary>
    NullableInteger = 21,

    /// <summary>
    /// Represents that the setting has an nullable date/time value.
    /// </summary>
    NullableDateTime = 22,

    /// <summary>
    /// Represents that the setting has an nullable string value.
    /// </summary>
    NullableString = 23,

    /// <summary>
    /// Represents that the setting has an nullable bit value.
    /// </summary>
    NullableBit = 24,

    /// <summary>
    /// Represents that the setting has an nullable float value.
    /// </summary>
    NullableFloat = 25,

    /// <summary>
    /// Represents that the setting has an nullable binary value.
    /// </summary>
    NullableBinary = 26
  }
}
