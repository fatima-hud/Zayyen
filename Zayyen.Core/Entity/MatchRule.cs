namespace Zayyen.Core.Entity
{
    public class MatchRule
    {
        public enType Type { get; set; }

        public enOccasion Occasion { get; set; }

        public MatchRule(enType type, enOccasion occasion)
        {
            Type = type;
            Occasion = occasion;
        }
    }
}
