
export const getUserNameFromToken = () => {
  const token = localStorage.getItem("token");
  if (!token) return null;

  const payloadBase64 = token.split('.')[1];
  const payload = JSON.parse(atob(payloadBase64));

  return payload.sub;
};
