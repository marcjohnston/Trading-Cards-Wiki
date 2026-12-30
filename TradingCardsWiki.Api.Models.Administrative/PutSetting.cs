using System;

namespace TradingCardsWiki.Api.Models
{
  /// <summary>
  /// Represents the properties needed to create or edit a setting.
  /// </summary>
  public class PutSetting
  {
    /// <summary>
    /// A long description of the setting.
    /// </summary>
    public string LongDescription { get; set; } = default!;

    /// <summary>
    /// A short description of the setting.  Maximum length is 50 characters.
    /// </summary>
    public string ShortDescription { get; set; } = default!;

    /// <summary>
    /// The type of data the setting references.
    /// </summary>
    public SettingDataTypeEnum DataType { get; set; } = default!;

    /// <summary>
    /// The integer value of the setting, when the DataType property is set to 1.
    /// </summary>
    public int? IntValue { get; set; } = default!;

    /// <summary>
    /// The date-time value of the setting, when the DataType property is set to 2.
    /// </summary>
    public DateTime? DateTimeValue { get; set; } = default!;

    /// <summary>
    /// The string value of the setting, when the DataType property is set to 3.
    /// </summary>
    public string? StringValue { get; set; } = default!;

    /// <summary>
    /// The bit/boolean value of the setting, when the DataType property is set to 4.
    /// </summary>
    public bool? BitValue { get; set; } = default!;

    /// <summary>
    /// The floating-point value of the setting, when the DataType property is set to 5.
    /// </summary>
    public float? FloatValue { get; set; } = default!;

    /// <summary>
    /// The binary value of the setting, when the DataType property is set to 6.
    /// </summary>
    public byte[]? BinaryValue { get; set; } = default!;
  }
}
