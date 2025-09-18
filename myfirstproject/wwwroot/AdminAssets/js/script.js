// Example dynamic data simulation
document.addEventListener("DOMContentLoaded", () => {
  document.getElementById("totalUsers").textContent = "500";
  document.getElementById("totalMessages").textContent = "10,000";
  document.getElementById("activeServices").textContent = "75";
  document.getElementById("pendingRequests").textContent = "25";
});
document.addEventListener("DOMContentLoaded", () => {
  const users = [
    { id: 1, name: "John Doe", email: "john@example.com", status: "Active" },
    { id: 2, name: "Alice Smith", email: "alice@example.com", status: "Blocked" },
    { id: 3, name: "Bob Johnson", email: "bob@example.com", status: "Active" },
  ];

  const tableBody = document.getElementById("userTableBody");

  users.forEach(user => {
    const tr = document.createElement("tr");

    tr.innerHTML = `
      <td>${user.id}</td>
      <td>${user.name}</td>
      <td>${user.email}</td>
      <td>${user.status}</td>
      <td>
        <button class="btn btn-approve">Approve</button>
        <button class="btn btn-block">Block</button>
      </td>
    `;

    tableBody.appendChild(tr);
  });
});
document.addEventListener("DOMContentLoaded", () => {
  const messages = [
    { id: 1, from: "john@example.com", to: "alice@example.com", msg: "Hello Alice!", date: "2025-08-25" },
    { id: 2, from: "bob@example.com", to: "mark@example.com", msg: "Let's meet tomorrow.", date: "2025-08-24" },
    { id: 3, from: "alice@example.com", to: "john@example.com", msg: "Sure, see you!", date: "2025-08-23" }
  ];

  const tableBody = document.getElementById("messageTableBody");

  messages.forEach(msg => {
    const tr = document.createElement("tr");

    tr.innerHTML = `
      <td>${msg.id}</td>
      <td>${msg.from}</td>
      <td>${msg.to}</td>
      <td>${msg.msg}</td>
      <td>${msg.date}</td>
      <td><button class="btn btn-block">Delete</button></td>
    `;

    tableBody.appendChild(tr);
  });
});
document.addEventListener("DOMContentLoaded", () => {
  const requests = [
    { id: 1, from: "alice@example.com", to: "john@example.com", status: "Pending" },
    { id: 2, from: "mark@example.com", to: "jane@example.com", status: "Pending" }
  ];

  const tableBody = document.getElementById("requestTableBody");

  requests.forEach(req => {
    const tr = document.createElement("tr");

    tr.innerHTML = `
      <td>${req.id}</td>
      <td>${req.from}</td>
      <td>${req.to}</td>
      <td>${req.status}</td>
      <td>
        <button class="btn btn-approve">Approve</button>
        <button class="btn btn-block">Reject</button>
      </td>
    `;

    tableBody.appendChild(tr);
  });
});
document.addEventListener("DOMContentLoaded", () => {
  const form = document.getElementById("settingsForm");

  form.addEventListener("submit", (e) => {
    e.preventDefault();

    const email = document.getElementById("adminEmail").value.trim();
    const password = document.getElementById("adminPassword").value;
    const confirm = document.getElementById("confirmPassword").value;

    if (password !== confirm) {
      alert("Passwords do not match.");
      return;
    }

    // Simulate API call or success
    alert("Settings updated successfully!");
    form.reset();
  });
});


