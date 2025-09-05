
/* validate and ip address with the given condition
 * - must be a valid IPv4 address
 * it must be in the range of 0-256
 * it does not have leading zeros
 * only numeric charcters and dots are allowed
 */
string ipv4 = "192.168.0.109";
bool isValid = IsValidIPv4(ipv4);
Console.WriteLine($"The IP address {ipv4} is valid: {isValid}");
bool IsValidIPv4(string ipAddress)
{
    if (string.IsNullOrWhiteSpace(ipAddress))
        return false;
    string[] segments = ipAddress.Split('.');
    if (segments.Length != 4)
        return false;
    foreach (string segment in segments)
    {
        // Check if the segment is numeric
        if (!int.TryParse(segment, out int number))
            return false;
        // Check for leading zeros
        if (segment.Length > 1 && segment.StartsWith("0"))
            return false;
        // Check the range of the segment
        if (number < 0 || number > 255)
            return false;
    }
    return true;
}