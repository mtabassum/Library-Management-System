export const PHONE_DIGITS = 10;

// Keeps only 0-9. "(313) 555-0101" -> "3135550101"
export function phoneDigits(value: string): string {
  return value.replace(/\D/g, "");
}

// Formats as many digits as there are, so it also works while someone types:
// "313" -> "(313", "313555" -> "(313) 555", "3135550101" -> "(313) 555-0101".
// Anything past 10 digits is dropped.
export function formatPhone(value: string): string {
  const d = phoneDigits(value).slice(0, PHONE_DIGITS);
  if (d.length === 0) return "";
  if (d.length <= 3) return `(${d}`;
  if (d.length <= 6) return `(${d.slice(0, 3)}) ${d.slice(3)}`;
  return `(${d.slice(0, 3)}) ${d.slice(3, 6)}-${d.slice(6)}`;
}
