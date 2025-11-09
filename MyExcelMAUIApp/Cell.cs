using System.Collections.Generic;

namespace MyExcelMAUIApp
{
    public class Cell
    {
        /// <summary>
        /// Формула, яку ввів користувач (наприклад, "=A1+5" або просто "25").
        /// </summary>
        public string Formula { get; set; } = string.Empty;

        /// <summary>
        /// Обчислене значення цієї формули.
        /// </summary>
        public double Value { get; set; } = 0.0;

        /// <summary>
        /// Список комірок, від яких ця комірка залежить (наприклад, [ "A1", "B2" ]).
        /// Це потрібно для побудови графу залежностей і правильного перерахунку.
        /// </summary>
        public List<string> Dependencies { get; private set; } = new List<string>();

        /// <summary>
        /// Зберігає текст помилки, якщо формула невірна (наприклад, "#ERROR!" або "#DIV/0!").
        /// Це потрібно для "локалізації помилок" з ваших вимог.
        /// </summary>
        public string? Error { get; set; } = null;

        /// <summary>
        /// Вказує, чи потрібно перераховувати цю комірку.
        /// </summary>
        public bool IsDirty { get; set; } = true;

        // Ви можете додати сюди інші властивості, наприклад, форматування (жирний, колір)
    }
}
