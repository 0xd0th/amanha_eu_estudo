using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Phone/Availability Profile", fileName = "phone_context")]
public class PhoneAvailabilityProfile : ScriptableObject
{
    public string contextId;
    public List<string> availableAppIds = new List<string>();
}
