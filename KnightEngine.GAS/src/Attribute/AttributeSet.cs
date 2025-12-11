using System.Collections.Generic;

namespace KnightEngine.GAS.Attribute
{
    public abstract class AttributeSet
    {
        public Dictionary<string, EntityAttribute> AttributeMap { get; } = [];

        protected EntityAttribute InitializeAttribute(
            string attributeName,
            int defaultValue,
            int minValue = int.MinValue,
            int maxValue = int.MaxValue,
            int chanels = 1
        )
        {
            string attributeKey = $"{GetType().Name}.{attributeName}";
            EntityAttribute attribute = new EntityAttribute(attributeKey, defaultValue, minValue, maxValue, chanels);
            AttributeMap.Add(attributeKey, attribute);
            attribute.OnValueChanged += AttributeOnValueChanged;
            return attribute;
        }

        protected virtual void AttributeOnValueChanged(EntityAttribute attribute, int change)
        {
        }
    }
}