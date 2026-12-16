using Microsoft.Xna.Framework.Graphics;
using StardewValley.Buffs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StardewSurvivalProject.source.effects
{
    public class CustomEffect
    {
        public string id;

        // Hold i18n keys; resolved on read so the language chosen after mod load (e.g. Android) is respected.
        private string displayNameKey;
        public string displayName => StardewSurvivalProject.source.utils.I18n.Get(displayNameKey);

        private string descriptionKey;
        public string description => StardewSurvivalProject.source.utils.I18n.Get(descriptionKey);

        public int duration;

        public Texture2D iconTexture;

        public BuffEffects effects;

        public bool isDebuff = false;

        public CustomEffect(string id, string displayName, string description, Texture2D iconTexture, int duration, BuffEffects effects = null, bool isDebuff = false)
        {
            this.id = id;
            this.displayNameKey = displayName;
            this.descriptionKey = description;
            this.iconTexture = iconTexture;
            this.duration = duration;
            this.effects = effects;
            this.isDebuff = isDebuff;
        }
    }
}
