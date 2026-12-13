namespace Jakar.Extensions;


[SuppressMessage("ReSharper", "PartialTypeWithSinglePart")]
public static partial class Enums
{
    public static bool ToEnum<TResult>( this string input, out TResult result, bool ignoreCase = true )
        where TResult : struct => Enum.TryParse(input, ignoreCase, out result);


    /// <summary> Inspired by <seealso href="https://stackoverflow.com/a/8086788/9530917"/> </summary>
    /// <typeparam name="TEnum"> </typeparam>
    /// <typeparam name="TValue"> </typeparam>
    /// <returns> </returns>
    [RequiresDynamicCode(nameof(GetEnumNamedValues))] public static FrozenDictionary<string, TValue> GetEnumNamedValues<TEnum, TValue>()
        where TEnum : unmanaged, Enum => NamedValues<TEnum, TValue>.Values; // built once per (TEnum, TValue): it was rebuilt on every call


    [RequiresDynamicCode(nameof(GetEnumNamedValues))] private static FrozenDictionary<string, TValue> CreateEnumNamedValues<TEnum, TValue>()
        where TEnum : unmanaged, Enum
    {
        IEnumerable<TValue> values = Enum.GetValues<TEnum>().Cast<TValue>();

        return values.ToFrozenDictionary(keySelector, elementSelector);

        static string keySelector( TValue item ) => Enum.GetName(typeof(TEnum), item ?? throw new ArgumentNullException(nameof(item))) ?? throw new NullReferenceException(nameof(item));

        static TValue elementSelector( TValue item ) => item;
    }


    public static TEnum GetEnumValue<TEnum>( this IReadOnlyDictionary<string, TEnum> dictionary, TEnum value )
        where TEnum : Enum
    {
        string name = value.ToString(); // once, not once per entry

        foreach ( KeyValuePair<string, TEnum> pair in dictionary )
        {
            if ( string.Equals(pair.Key, name, StringComparison.Ordinal) ) { return pair.Value; }
        }

        throw new InvalidOperationException("Sequence contains no matching element");
    }


    [RequiresDynamicCode(nameof(GetEnumValue))] public static TValue GetEnumValue<TValue, TEnum>( this TEnum value )
        where TEnum : unmanaged, Enum => NamedValues<TEnum, TValue>.Values.TryGetValue(value.ToString(), out TValue? result)
                                             ? result
                                             : throw new InvalidOperationException("Sequence contains no matching element");



    private static class NamedValues<TEnum, TValue>
        where TEnum : unmanaged, Enum
    {
        [SuppressMessage("AOT", "IL3050", Justification = "Only reached through GetEnumNamedValues / GetEnumValue, which carry RequiresDynamicCode.")]
        public static readonly FrozenDictionary<string, TValue> Values = CreateEnumNamedValues<TEnum, TValue>();
    }
}
