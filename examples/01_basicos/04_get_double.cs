var opt = new PromptDoubleOptions("\nDiámetro [m]: ")
{
    AllowNegative = false,
    AllowZero = false,
    DefaultValue = 0.10,
    UseDefaultValue = true
};
var res = ed.GetDouble(opt);
