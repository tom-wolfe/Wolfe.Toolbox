using System.CommandLine;
using System.CommandLine.Completions;

namespace Wolfe.Toolbox.CommandLine;

/// <summary>
/// Extension methods for options and arguments that take an enum.
/// </summary>
public static class EnumSymbolExtensions
{
    extension<T>(Option<T> option) where T : struct, Enum
    {
        /// <summary>
        /// Offers the values in lower case, in help and completions. System.CommandLine already accepts them in any case.
        /// </summary>
        public Option<T> UseLowerCaseValues()
        {
            Offer<T>(option.CompletionSources);
            return option;
        }
    }

    extension<T>(Option<T?> option) where T : struct, Enum
    {
        /// <summary>
        /// Offers the values in lower case, in help and completions. System.CommandLine already accepts them in any case.
        /// </summary>
        public Option<T?> UseLowerCaseValues()
        {
            Offer<T>(option.CompletionSources);
            return option;
        }
    }

    extension<T>(Argument<T> argument) where T : struct, Enum
    {
        /// <summary>
        /// Offers the values in lower case, in help and completions. System.CommandLine already accepts them in any case.
        /// </summary>
        public Argument<T> UseLowerCaseValues()
        {
            Offer<T>(argument.CompletionSources);
            return argument;
        }
    }

    extension<T>(Argument<T?> argument) where T : struct, Enum
    {
        /// <summary>
        /// Offers the values in lower case, in help and completions. System.CommandLine already accepts them in any case.
        /// </summary>
        public Argument<T?> UseLowerCaseValues()
        {
            Offer<T>(argument.CompletionSources);
            return argument;
        }
    }

    private static void Offer<T>(List<Func<CompletionContext, IEnumerable<CompletionItem>>> sources) where T : struct, Enum
    {
        sources.Clear();
        sources.Add([.. Enum.GetNames<T>().Select(name => name.ToLowerInvariant())]);
    }
}
