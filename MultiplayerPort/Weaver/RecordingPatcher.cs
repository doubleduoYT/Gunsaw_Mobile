using System.Collections.Generic;
using System.Reflection;
using HarmonyLib.Public.Patching;
using MonoMod.Utils;

namespace HGSoft.GunsawWeaver
{
    internal sealed class RecordingPatcher : MethodPatcher
    {
        public static readonly Dictionary<MethodBase, DynamicMethodDefinition> Bodies =
            new Dictionary<MethodBase, DynamicMethodDefinition>();

        private DynamicMethodDefinition current;

        public RecordingPatcher(MethodBase original) : base(original) { }

        public override DynamicMethodDefinition PrepareOriginal()
        {
            current = new DynamicMethodDefinition(Original);
            return current;
        }

        public override MethodBase DetourTo(MethodBase replacement)
        {
            Bodies[Original] = current;
            return replacement;
        }

        public override DynamicMethodDefinition CopyOriginal()
        {
            return new DynamicMethodDefinition(Original);
        }

        public static void Install()
        {
            PatchManager.ClearAllPatcherResolvers();
            PatchManager.ResolvePatcher += (sender, args) =>
            {
                args.MethodPatcher = new RecordingPatcher(args.Original);
            };
        }
    }
}
