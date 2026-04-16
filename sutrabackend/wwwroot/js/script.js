const form = document.getElementById("size-form");
const resultDiv = document.getElementById("result");
const genderSelect = document.getElementById("gender");
const hijabGroup = document.getElementById("hijab-group");
const hijabSelect = document.getElementById("hijab");
const body = document.body;
const bookingSection = document.getElementById("booking-section");
const bookingBtn = document.getElementById("booking-btn");

if (genderSelect) {
    genderSelect.addEventListener("change", () => {
        const gender = genderSelect.value;

        if (gender === "male") {
            body.style.backgroundImage = "url('images/male.jpg')";
            body.style.backgroundPosition = "left center";
            if (hijabGroup) {
                hijabGroup.classList.add("hidden");
            }
            if (hijabSelect) {
                hijabSelect.value = "";
            }
        } else if (gender === "female") {
            body.style.backgroundImage = "url('images/female.jpg')";
            body.style.backgroundPosition = "right center";
            if (hijabGroup) {
                hijabGroup.classList.remove("hidden");
            }
        } else {
            body.style.backgroundImage = "url('images/default.jpg')";
            body.style.backgroundPosition = "center center";
            if (hijabGroup) {
                hijabGroup.classList.add("hidden");
            }
            if (hijabSelect) {
                hijabSelect.value = "";
            }
        }
    });
}

if (bookingBtn) {
    bookingBtn.addEventListener("click", () => {
        window.location.href = "booking.html";
    });
}

if (form) {
    form.addEventListener("submit", async (e) => {
        e.preventDefault();

        const userName = localStorage.getItem("sutraUserName") || "";
        const userEmail = localStorage.getItem("sutraUserEmail") || "";

        const height = document.getElementById("height").value;
        const weight = document.getElementById("weight").value;
        const age = document.getElementById("age").value;
        const gender = document.getElementById("gender").value;
        const hijab = hijabSelect ? hijabSelect.value : "";

        try {
            const response = await fetch("https://localhost:7190/api/profile/calculate", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    name: userName,
                    email: userEmail,
                    height: Number(height),
                    weight: Number(weight),
                    age: Number(age),
                    gender: gender,
                    hijab: gender === "female" ? hijab : ""
                })
            });

            const data = await response.json();

            if (!response.ok) {
                resultDiv.classList.remove("hidden");
                resultDiv.innerHTML = `<p style="color:red;">${data.error || "حدث خطأ"}</p>`;

                if (bookingSection) {
                    bookingSection.classList.add("hidden");
                }
                return;
            }

            resultDiv.classList.remove("hidden");
            resultDiv.innerHTML = `
                <h3>النتيجة</h3>
                <p><strong>BMI:</strong> ${data.bmi}</p>
                <p><strong>المقاس:</strong> ${data.size}</p>
                <p><strong>الاقتراح:</strong> ${data.aiStyleSuggestion}</p>
                <p><strong>الرسالة:</strong> ${data.message}</p>
            `;

            if (bookingSection) {
                bookingSection.classList.remove("hidden");
            }
        } catch (error) {
            resultDiv.classList.remove("hidden");
            resultDiv.innerHTML = `<p style="color:red;">خطأ في الاتصال بالـ API</p>`;

            if (bookingSection) {
                bookingSection.classList.add("hidden");
            }

            console.error(error);
        }
    });
}