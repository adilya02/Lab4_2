using System;

namespace Lab_4._1.Annotations
{
    /// <summary>
    /// Атрибут для ReSharper, указывающий, что метод вызывает событие PropertyChanged
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class INotifyPropertyChangedInvocatorAttribute : Attribute
    {
        /// <summary>
        /// Пустой конструктор
        /// </summary>
        public INotifyPropertyChangedInvocatorAttribute() { }

        /// <summary>
        /// Конструктор с именем параметра
        /// </summary>
        /// <param name="parameterName">Имя параметра</param>
        public INotifyPropertyChangedInvocatorAttribute(string parameterName)
        {
            ParameterName = parameterName;
        }

        /// <summary>
        /// Имя параметра
        /// </summary>
        public string ParameterName { get; private set; }
    }
}