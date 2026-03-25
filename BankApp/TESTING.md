# 🧪 Testing Scenarios

## Test 1 — Create New Customer ✅

**Input:**
- Full Name: John Doe
- National ID: AZE999999999
- Email: johndoe@test.com
- Phone: 0501234567
- Date of Birth: 1990-01-15

**Expected Output:** Customer created successfully with a unique ID

**Actual Output:** ✔ Customer created successfully! ID: 4

---

## Test 2 — Deposit Funds ✅

**Input:**
- Account ID: 1
- Amount: 500
- Description: Salary deposit

**Expected Output:** Deposit successful, balance increases by 500

**Actual Output:** ✔ Deposit successful! New Balance: $2,000.00

---

## Test 3 — Withdraw with Insufficient Funds ✅

**Input:**
- Account ID: 1
- Amount: 999999

**Expected Output:** Error — insufficient funds message

**Actual Output:** ✘ Insufficient funds. Tried to withdraw $999,999.00, but balance is $2,000.00.

---

## Test 4 — Transfer Between Accounts ✅

**Input:**
- From Account ID: 1
- To Account ID: 2
- Amount: 200

**Expected Output:** Transfer successful, balance decreases in account 1, increases in account 2

**Actual Output:** ✔ Transfer successful! From Account Balance: $1,800.00 | To Account Balance: $5,200.00

---

## Test 5 — Close Account with Non-Zero Balance ✅

**Input:**
- Account ID: 1 (Balance: $1,800.00)

**Expected Output:** Error — balance must be zero before closing

**Actual Output:** ✘ Account balance must be zero before closing.

---

## Test 6 — Soft Delete and Restore Customer ✅

**Input:**
- Delete Customer ID: 1
- Restore Customer ID: 1

**Expected Output:** Customer deleted, then restored successfully

**Actual Output:** ✔ Customer deleted! → ✔ Customer restored successfully!