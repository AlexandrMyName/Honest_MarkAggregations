using System.ComponentModel;
using System.Globalization; 
using System.Reflection; 


namespace rabbit_lib.Abstracts
{

    public static class EnumHelper
    {

        /// <summary>
        /// 
        /// </summary>
        public static string Description(this Enum value)
        {
            try
            {
                var attributes = value.GetType().GetField(value.ToString()).GetCustomAttributes(typeof(DescriptionAttribute), false);
                if (attributes.Any())
                    return (attributes.First() as DescriptionAttribute).Description;
                TextInfo ti = CultureInfo.CurrentCulture.TextInfo;
                return ti.ToTitleCase(ti.ToLower(value.ToString().Replace("_", " ")));
            }
            catch (Exception ex) { return "Ошибка преобразования EnumToString"; }
        }


        public static string? Contantanate(params Enum[] values)
        {
            try
            {

                string contance = string.Empty;
                foreach(var value in values)
                {
                     var attributes = value.GetType().GetField(value.ToString()).GetCustomAttributes(typeof(DescriptionAttribute), false);
                     
                     TextInfo ti = CultureInfo.CurrentCulture.TextInfo;
                     var desc = ti.ToTitleCase(ti.ToLower(value.ToString().Replace("_", " ")));
                    contance += desc + " ";
                }

                return contance;
            }
            catch (Exception ex) { return null; }
        }

        /// <summary>
        /// Извлечь наименование атрибута класса
        /// </summary>
        public static string Description(Type inf, string nameAttribute)
        {
            string myAttrebute = "Не выбрано";

            foreach (CustomAttributeData customAttributeData in inf.CustomAttributes)
            {
                if (customAttributeData.AttributeType.Name == nameAttribute) myAttrebute = customAttributeData.ConstructorArguments[0].Value.ToString();
            }
            return myAttrebute;
        }

        public static IEnumerable<ValueDescription> GetAllValuesAndDescriptions(Type t)
        {
            if (!t.IsEnum) throw new ArgumentException($"{nameof(t)} must be an enum type");
            return Enum.GetValues(t).Cast<Enum>().Select((e) => new ValueDescription() { Value = e, Description = e.Description() }).ToList();
        }

        /// <summary>
        /// Привести значение byte к любому enum
        /// </summary>
        /// <param name="enumType"></param>
        /// <param name="value"></param>
        /// <returns> Возвращается новый экземпляр Enum с заданным значением </returns>
        public static Enum ByteToEnum(Enum enumType, byte value)
        {
            Enum enumOut = (Enum)Activator.CreateInstance(enumType.GetType());
            enumOut.GetType().GetField("value__").SetValue(enumOut, value);
            return enumOut;
        }
        /// <summary>
        /// Получить значение любого Enum
        /// </summary>
        /// <param name="enumType"></param>
        /// <returns></returns>
        public static byte EnumToByte(Enum enumType)
        {
            int value = (int)enumType.GetType().GetField("value__").GetValue(enumType);
            return Convert.ToByte(value);
        }

        public static Dictionary<T, string> GetEnumValuesAndDescriptions<T>() where T : Enum
        {
            var type = typeof(T);
            var enumValues = Enum.GetValues(type).Cast<T>();
            var enumDescriptions = new Dictionary<T, string>();

            foreach (var value in enumValues)
            {
                var fieldInfo = type.GetField(value.ToString());
                var descriptionAttribute = fieldInfo.GetCustomAttribute<DescriptionAttribute>();
                var description = descriptionAttribute != null ? descriptionAttribute.Description : value.ToString();

                enumDescriptions.Add(value, description);
            }

            return enumDescriptions.ToDictionary(kvp => (T)Enum.Parse(typeof(T), kvp.Key.ToString()), kvp => kvp.Value);
        }

        public static Dictionary<T, string> GetEnumValuesAndNames<T>() where T : Enum
        {
            var type = typeof(T);
            var enumValues = Enum.GetValues(type).Cast<T>();

            var enumDescriptions = new Dictionary<T, string>();

            foreach (var value in enumValues)
            {
                var typeName = type.Name;
                var enumName = value.ToString();

                enumDescriptions.Add(value, enumName);
            }

            return enumDescriptions;
        }

        public static bool IsSbyteInEnum<TEnum>(sbyte value) where TEnum : Enum => Enum.IsDefined(typeof(TEnum), value);


        public static TEnum SbyteToEnum<TEnum>(sbyte value) where TEnum : Enum
        {

            if (Enum.IsDefined(typeof(TEnum), value)) return (TEnum)Enum.ToObject(typeof(TEnum), value);
            else throw new ArgumentException($"Value {value} is not defined in enum {typeof(TEnum)}.");
        }
    }

    public class ValueDescription
    {

        private Enum _value;
        public Enum Value
        {
            get => _value;
            set => _value = value;
        }

        private string _description;

        public string Description
        {
            get => _description;
            set => _description = value;
        }

    }
}
