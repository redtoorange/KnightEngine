using KnightEngine.GAS.Abilities;
using KnightEngine.GAS.Attribute;
using KnightEngine.GAS.Effects;
using KnightEngine.GAS.Events;
using KnightEngine.GAS.Tags;

namespace KnightEngine.GAS
{
    public class GameplayAbilityComponent
    {
        public AttributesManager AttributesManager { get; }
        public TagsManager TagsManager { get; }
        public EffectsManager EffectsManager { get; }
        public AbilitiesManager AbilitiesManager { get; }
        public EventsManager EventsManager { get; }

        public GameplayAbilityComponent()
        {
            AttributesManager = new AttributesManager();
            TagsManager = new TagsManager();
            EffectsManager = new EffectsManager();
            AbilitiesManager = new AbilitiesManager();
            EventsManager = new EventsManager();
        }
    }
}