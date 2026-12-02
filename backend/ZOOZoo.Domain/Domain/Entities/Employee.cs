using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Domain.Entities
{
    public class Employee
    {
        private Employee()
        {
            Name = null!;
        }

        public Employee(int id, string name, EmployeeRole roleName, bool isAvailable)
        {
            if (id < 0)
                throw new ArgumentOutOfRangeException(nameof(id), id, "ID не может быть отрицательным.");

            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            Id = id;
            Name = name;
            RoleName = ValidateRole(roleName, nameof(roleName));
            IsAvailable = isAvailable;
        }

        public int Id { get; private set; }
        public string Name { get; private set; }
        public EmployeeRole RoleName { get; private set; }
        public bool IsAvailable { get; private set; }

        public void ChangeRole(EmployeeRole newRole) =>
            RoleName = ValidateRole(newRole, nameof(newRole));

        public bool CanPerform(EmployeeOperation operation) => RoleName switch
        {
            EmployeeRole.Zookeeper => operation == EmployeeOperation.Feed,
            EmployeeRole.Veterinarian => operation == EmployeeOperation.Treat,
            _ => false
        };

        private static EmployeeRole ValidateRole(EmployeeRole role, string parameterName)
        {
            if (!Enum.IsDefined(role))
                throw new ArgumentOutOfRangeException(parameterName, role, "Неизвестная роль сотрудника.");

            return role;
        }
    }
}
