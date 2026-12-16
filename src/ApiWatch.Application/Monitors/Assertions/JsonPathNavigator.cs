using System.Text.Json;

namespace ApiWatch.Application.Monitors.Assertions
{
    public static class JsonPathNavigator
    {
        public static bool TryFind(JsonElement root, string path, out JsonElement result)
        {
            result = root;

            if (string.IsNullOrWhiteSpace(path) || path[0] != '$')
            {
                return false;
            }

            var index = 1;

            while (index < path.Length)
            {
                if (path[index] == '.')
                {
                    var end = path.IndexOfAny(new[] { '.', '[' }, index + 1);
                    if (end == -1)
                    {
                        end = path.Length;
                    }

                    var name = path[(index + 1)..end];

                    if (name.Length == 0
                        || result.ValueKind != JsonValueKind.Object
                        || !result.TryGetProperty(name, out result))
                    {
                        return false;
                    }

                    index = end;
                }
                else if (path[index] == '[')
                {
                    var end = path.IndexOf(']', index);

                    if (end == -1
                        || !int.TryParse(path[(index + 1)..end], out var arrayIndex)
                        || result.ValueKind != JsonValueKind.Array
                        || arrayIndex < 0
                        || arrayIndex >= result.GetArrayLength())
                    {
                        return false;
                    }

                    result = result[arrayIndex];
                    index = end + 1;
                }
                else
                {
                    return false;
                }
            }

            return true;
        }
    }
}