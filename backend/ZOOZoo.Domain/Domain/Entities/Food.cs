using System;
using System.Collections.Generic;
using System.Linq;
using ZOOZoo.Domain.Domain.Enums;
using ZOOZoo.Domain.Domain.SharedCode;

namespace ZOOZoo.Domain.Domain.Entities
{
    public class Food
    {
        public int Id { get; init; }
        public string Name { get; private set; }
        public string? Description { get; private set; }
        public FoodCategory FoodCategory { get; private set; }
        public FoodUnit FoodUnit { get; private set; }

        private readonly List<string> vitamins = new();
        public IReadOnlyList<string> Vitamins => vitamins.AsReadOnly();

        public bool IsAvailable { get; private set; }

        private Food(
            int id,
            string name,
            string? description,
            FoodCategory foodCategory,
            FoodUnit foodUnit,
            List<string>? vitamins,
            bool isAvailable)
        {
            Id = id;
            Name = name;
            Description = description?.Trim();
            FoodCategory = foodCategory;
            FoodUnit = foodUnit;
            this.vitamins = vitamins?
                .Select(v => v.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();
            IsAvailable = isAvailable;
        }

        public static Food Create(
            int id,
            string name,
            FoodCategory foodCategory,
            FoodUnit foodUnit,
            List<string>? vitamins = null,
            bool isAvailable = true,
            string? description = null)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Идентификатор должен быть положительным!");

            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            if (vitamins != null && vitamins.Any(string.IsNullOrWhiteSpace))
            {
                throw new ArgumentException(
                    "Название витамина не может быть пустым!",
                    nameof(vitamins));
            }

            ValidationEnum<FoodCategory>.ValidateEnum(foodCategory, nameof(foodCategory));
            ValidationEnum<FoodUnit>.ValidateEnum(foodUnit, nameof(foodUnit));

            return new Food(id, name.Trim(), description, foodCategory, foodUnit, vitamins, isAvailable);
        }

        public void SetAvailability(bool isAvailable)
        {
            IsAvailable = isAvailable;
        }

        public void AddVitamin(string vitamin)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(vitamin);
            var trimmed = vitamin.Trim();

            if (!vitamins.Contains(trimmed, StringComparer.OrdinalIgnoreCase))
                vitamins.Add(trimmed);
        }

        public void UpdateDescription(string? description)
        {
            Description = description?.Trim();
        }
    }
}
