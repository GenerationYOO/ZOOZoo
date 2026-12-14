using System;
using System.Collections.Generic;
using System.Text;

namespace ZOOZoo.Application.Services
{
    /// <summary>Данные для регистрации посетителя.</summary>
    public sealed record CreateVisitorRequest
    {
        /// <summary>Обязательное имя посетителя.</summary>
        public required string Name { get; init; }

        /// <summary>Обязательная дата рождения посетителя.</summary>
        public required DateOnly BirthDate { get; init; }
    }
}
