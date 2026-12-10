import { useState, type FormEvent, type ReactNode } from "react";
import { ApiError } from "../../../api/client";
import { findMembers, registerMember } from "./memberDetailsApi";
import type { MemberSearchItem, RegisterMemberResult } from "./types";
import { PHONE_DIGITS, formatPhone, phoneDigits } from "../../../utils/phone";
import styles from "./AddMemberForm.module.css";

type FieldName = "name" | "phone" | "address";
type FieldErrors = Partial<Record<FieldName, string>>;

// Same limits as the Members table and the API validator.
const NAME_MAX = 100;
const ADDRESS_MAX = 250;

// The "Add a member" form on /members.
//
// Saving is two steps:
//   1. GET /members/find?searchType=Phone -- is this number already used?
//      If yes, show who has it and let the librarian decide (families share).
//   2. POST /members -- create the member, then hand the result to the page.
export default function AddMemberForm({
  onAdded,
  onView,
}: {
  onAdded: (result: RegisterMemberResult, name: string) => void;
  onView: (memberId: number) => void;
}) {
  const [name, setName] = useState("");
  const [phone, setPhone] = useState(""); // what the librarian sees: "(313) 555-0101"
  const [address, setAddress] = useState("");
  const [errors, setErrors] = useState<FieldErrors>({});
  const [formError, setFormError] = useState("");
  const [sharedWith, setSharedWith] = useState<MemberSearchItem[]>([]);
  const [busy, setBusy] = useState(false);

  function validate(): FieldErrors {
    const found: FieldErrors = {};
    const trimmedName = name.trim();
    const trimmedAddress = address.trim();

    if (!trimmedName) found.name = "Enter the member's name.";
    else if (trimmedName.length > NAME_MAX)
      found.name = `Name must be ${NAME_MAX} characters or fewer.`;

    if (phoneDigits(phone).length !== PHONE_DIGITS)
      found.phone = `Enter a ${PHONE_DIGITS}-digit phone number.`;

    if (!trimmedAddress) found.address = "Enter the member's address.";
    else if (trimmedAddress.length > ADDRESS_MAX)
      found.address = `Address must be ${ADDRESS_MAX} characters or fewer.`;

    return found;
  }

  // A 400 from the API carries messages keyed by property name ("Phone").
  // Show them under the matching field; anything else goes above the buttons.
  function showError(error: unknown): void {
    if (error instanceof ApiError && error.validationErrors) {
      const fromApi: FieldErrors = {};
      for (const [key, messages] of Object.entries(error.validationErrors)) {
        const field = key.toLowerCase() as FieldName;
        if (field === "name" || field === "phone" || field === "address") {
          fromApi[field] = messages[0];
        }
      }
      if (Object.keys(fromApi).length > 0) {
        setErrors(fromApi);
        return;
      }
    }
    setFormError(
      error instanceof Error ? error.message : "Something went wrong.",
    );
  }

  async function save(): Promise<void> {
    const result = await registerMember({
      name: name.trim(),
      phone: phoneDigits(phone),
      address: address.trim(),
    });
    onAdded(result, name.trim());
  }

  async function onSubmit(e: FormEvent<HTMLFormElement>): Promise<void> {
    e.preventDefault();
    setFormError("");

    const found = validate();
    setErrors(found);
    if (Object.keys(found).length > 0) return;

    setBusy(true);
    try {
      // Step 1: does anyone already have this number?
      const digits = phoneDigits(phone);
      const result = await findMembers("Phone", digits, 0);
      const sameNumber = result.members.filter(
        (m) => phoneDigits(m.phone) === digits,
      );

      if (sameNumber.length > 0) {
        setSharedWith(sameNumber);
        return;
      }

      // Step 2: nobody has it -- save.
      await save();
    } catch (error) {
      showError(error);
    } finally {
      setBusy(false);
    }
  }

  // "Add anyway" after the shared-phone warning.
  async function confirmShared(): Promise<void> {
    setBusy(true);
    setFormError("");
    try {
      await save();
    } catch (error) {
      setSharedWith([]);
      showError(error);
    } finally {
      setBusy(false);
    }
  }

  function clear(): void {
    setName("");
    setPhone("");
    setAddress("");
    setErrors({});
    setFormError("");
    setSharedWith([]);
  }

  const warning = sharedWith.length > 0;

  return (
    <form className={styles.form} onSubmit={(e) => void onSubmit(e)} noValidate>
      <Field label="Full name" error={errors.name}>
        <input
          className={
            errors.name ? `${styles.input} ${styles.inputBad}` : styles.input
          }
          value={name}
          maxLength={NAME_MAX}
          autoComplete="off"
          onChange={(e) => {
            setName(e.target.value);
            setSharedWith([]);
          }}
        />
      </Field>

      <Field label="Phone" error={errors.phone}>
        <input
          className={
            errors.phone ? `${styles.input} ${styles.inputBad}` : styles.input
          }
          value={phone}
          inputMode="tel"
          placeholder="(313) 555-0101"
          autoComplete="off"
          onChange={(e) => {
            // Formats as they type; only the digits are sent to the API.
            setPhone(formatPhone(e.target.value));
            setSharedWith([]);
          }}
        />
      </Field>

      <Field label="Address" error={errors.address}>
        <input
          className={
            errors.address ? `${styles.input} ${styles.inputBad}` : styles.input
          }
          value={address}
          maxLength={ADDRESS_MAX}
          placeholder="Street, city, state ZIP"
          autoComplete="off"
          onChange={(e) => setAddress(e.target.value)}
        />
      </Field>

      {formError && <div className={styles.formError}>{formError}</div>}

      {warning ? (
        <div className={styles.warn} role="alert">
          <strong>
            This phone number already belongs to an existing member.
          </strong>{" "}
          Family members can share a phone. Add this member anyway?
          <ul className={styles.warnList}>
            {sharedWith.map((m) => (
              <li key={m.id} className={styles.warnItem}>
                <span className={styles.warnCode}>{m.memberCode}</span>
                {m.name}
                <button
                  type="button"
                  className={styles.warnView}
                  onClick={() => onView(m.id)}
                >
                  View
                </button>
              </li>
            ))}
          </ul>
          <div className={styles.actions}>
            <button
              type="button"
              className={styles.btnGhost}
              onClick={() => setSharedWith([])}
              disabled={busy}
            >
              Go back
            </button>
            <button
              type="button"
              className={styles.btn}
              onClick={() => void confirmShared()}
              disabled={busy}
            >
              {busy ? "Adding\u2026" : "Add anyway"}
            </button>
          </div>
        </div>
      ) : (
        <div className={styles.actions}>
          <button
            type="button"
            className={styles.btnGhost}
            onClick={clear}
            disabled={busy}
          >
            Clear
          </button>
          <button type="submit" className={styles.btn} disabled={busy}>
            {busy ? "Adding\u2026" : "Add Member"}
          </button>
        </div>
      )}
    </form>
  );
}

function Field({
  label,
  error,
  children,
}: {
  label: string;
  error?: string;
  children: ReactNode;
}) {
  return (
    <label className={styles.field}>
      <span className={styles.label}>{label}</span>
      {children}
      {error && <span className={styles.fieldError}>{error}</span>}
    </label>
  );
}
