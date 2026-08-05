function decodeToken(token: string): any {
  const base64Url = token.split('.')[1];
  const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
  const jsonPayload = decodeURIComponent(
    atob(base64)
      .split('')
      .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
      .join('')
  );
  return JSON.parse(jsonPayload);
}

export function getUserIdFromToken(): number | null {
  const token = localStorage.getItem('token');
  if (!token) return null;

  try {
    const payload = decodeToken(token);
    console.log("Token İçindeki Tüm Claim'ler:", payload);

    // .NET claims için en yaygın alanları doğrudan kontrol edelim:
    const possibleKeys = Object.keys(payload);
    for (const key of possibleKeys) {
      if (key.endsWith('nameidentifier') || key.endsWith('name') || key === 'sub' || key === 'userId' || key === 'id') {
        return Number(payload[key]);
      }
    }

    return null;
  } catch (error) {
    console.error('Token çözülemedi:', error);
    return null;
  }
}

// Backend'deki JwtHelper, ClaimTypes.Role'ü token'a kısa "role" adıyla yazıyor
// (.NET'in JwtSecurityTokenHandler varsayılan outbound claim map'i sayesinde).
export function getRoleFromToken(): string | null {
  const token = localStorage.getItem('token');
  if (!token) return null;

  try {
    const payload = decodeToken(token);

    if (payload.role) return payload.role;

    // Olası tam URI biçimiyle de gelirse diye yedek kontrol
    const roleKey = Object.keys(payload).find(key => key.endsWith('/role') || key === 'role');
    return roleKey ? payload[roleKey] : null;
  } catch (error) {
    console.error('Token çözülemedi:', error);
    return null;
  }
}