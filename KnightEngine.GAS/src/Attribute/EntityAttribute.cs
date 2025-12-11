using System;
using System.Collections.Generic;

namespace KnightEngine.GAS.Attribute
{
    /// <summary>
    /// Represents a numeric property or characteristic of a gameplay object. Attributes can be used to model  a wide
    /// variety of values such as health, strength, ammunition, resources, position, scale, bonuses, or any other measurable
    /// aspect.
    /// </summary>
    public class EntityAttribute
    {
        private readonly ChannelData[] _channels;
        private readonly LinkedList<AttributeOverride> _attributeOverrides = [];

        public event Action<EntityAttribute, int> OnValueChanged;

        public string Key { get; private set; }
        public int BaseValue { get; private set; }
        public int CurrentValue { get; private set; }
        public int Max { get; }
        public int Min { get; }
        public int Modifier { get; private set; }
        public int Overflow { get; private set; }

        public int ValidModifier => Modifier - Overflow;

        internal int PendingValueChange { get; private set; }

        internal EntityAttribute(
            string key,
            int defaultValue,
            int minValue,
            int maxValue,
            int channels
        )
        {
            Key = key;
            Min = minValue;
            Max = maxValue;
            BaseValue = defaultValue;
            Modifier = 0;
            Overflow = 0;
            CurrentValue = BaseValue;

            _channels = new ChannelData[channels];
            for (int i = 0; i < channels; i++)
            {
                _channels[i] = new ChannelData
                {
                    Override = null,
                    FlatModifier = 0,
                    PercentModifier = 1
                };
            }
        }

        internal void SetMinValue(int newMinValue)
        {
        }

        internal void SetMaxValue(int newMaxValue)
        {
        }

        internal void ExecuteOverride(int newValue)
        {
        }

        internal void ExecuteFlatModifier(int value)
        {
        }

        internal void ExecutePercentModifier(float value)
        {
        }

        internal void AddOverride(AttributeOverride attributeOverrideData)
        {
        }

        internal void ClearOverride(in AttributeOverride attributeOverrideData)
        {
        }

        internal void AddFlatModifier(int value, int channel)
        {
        }

        internal void AddPercentModifier(float value, int channel)
        {
        }

        internal float CalculateMagnitudeUpToChannel(int finalChannel)
        {
            return 0.0f;
        }

        internal void ApplyPendingChanges()
        {
        }

        private void UpdateCachedValues()
        {
        }
    }
}