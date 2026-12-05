using System;
using System.Data;
using System.Text;

namespace ZOOZoo.Domain.Domain.SharedCode
{
    public static class ValidationEnum<TEnum>
        where TEnum: struct, Enum
    {
        public static TEnum ValidateEnum(TEnum enumElement, string parameterName)
        {
            if (!Enum.IsDefined(enumElement))
                throw new ArgumentOutOfRangeException(parameterName, enumElement, "Неизвестный элемент Enum'а");

            return enumElement;
        }
    }
}
