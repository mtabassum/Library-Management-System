// Keep in step with Library:TimeZone in the API's appsettings.json.
const LIBRARY_TIME_ZONE = "America/New_York";

// For moments (issued, returned), which the API sends as UTC. Not for due
// dates: those are calendar days and must not be converted.
export function formatMoment(iso: string): string {
  return new Date(iso).toLocaleDateString("en-US", {
    timeZone: LIBRARY_TIME_ZONE,
    month: "short",
    day: "numeric",
    year: "numeric",
  });
}

// The same day written as 2026-12-14.
export function momentToISODate(iso: string): string {
  // "en-CA" is the locale that writes dates as year-month-day.
  return new Date(iso).toLocaleDateString("en-CA", {
    timeZone: LIBRARY_TIME_ZONE,
  });
}
