using System;
using System.Data;
using System.Text;

namespace ZOOZoo.Domain.Domain.SharedCode
{
    public static class ValidationEnum
    {
        public static TEnum ValidateEnum<TEnum>(this TEnum enumElement, string parameterName)
            where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(enumElement))
                throw new ArgumentOutOfRangeException(parameterName, enumElement, "Неизвестный элемент Enum'а");

            return enumElement;
        }
    }
}
