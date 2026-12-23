
/* GENERAL SETTINGS */
* {
    margin: 0;
    padding: 0;
    box-sizing: border-box;
}

body {
    font-family: Arial, sans-serif;
    color: #222;
    background-color: #f8faff;
}

.container {
    width: 90%;
    max-width: 1200px;
    margin: 0 auto;
}

/* HEADER */
.header {
    background-color: #ffffff;
    padding: 22px 0;
    border-bottom: 1px solid #eeeeee;
}

.nav-container {
    display: flex;
    align-items: center;
    justify-content: space-between;
}

.logo {
    font-size: 26px;
    font-weight: 700;
    color: #172554;
    text-decoration: none;
}

.logo span {
    color: #2563eb;
}

.navbar {
    display: flex;
    gap: 35px;
}

.navbar a {
    text-decoration: none;
    color: #555;
    font-size: 15px;
    transition: 0.3s;
}

.navbar a:hover,
.navbar a.active {
    color: #2563eb;
}

.nav-button {
    text-decoration: none;
    background-color: #2563eb;
    color: #fff;
    padding: 12px 22px;
    border-radius: 8px;
    font-size: 14px;
    transition: 0.3s;
}

.nav-button:hover {
    background-color: #1d4ed8;
}

/* CONTACT SECTION */
.contact-section {
    padding: 80px 0;
}

.section-heading {
    text-align: center;
    margin-bottom: 55px;
}

.subtitle {
    color: #2563eb;
    font-size: 13px;
    font-weight: 700;
    letter-spacing: 3px;
}

.section-heading h1 {
    font-size: 46px;
    color: #172554;
    margin: 15px 0;
}

.section-heading h1 span {
    color: #2563eb;
}

.section-heading p {
    color: #777;
    font-size: 16px;
    line-height: 1.7;
}

/* CONTACT WRAPPER */
.contact-wrapper {
    display: grid;
    grid-template-columns: 0.8fr 1.2fr;
    background-color: #ffffff;
    border-radius: 16px;
    overflow: hidden;
    box-shadow: 0 10px 40px rgba(0, 0, 0, 0.06);
}

/* CONTACT INFORMATION */
.contact-info {
    background-color: #172554;
    color: #ffffff;
    padding: 45px 35px;
}

.contact-info h2 {
    font-size: 27px;
    margin-bottom: 15px;
}

.contact-info > p {
    color: #cbd5e1;
    line-height: 1.7;
    margin-bottom: 40px;
}

.info-item {
    display: flex;
    align-items: center;
    gap: 18px;
    margin-bottom: 30px;
}

.info-icon {
    width: 45px;
    height: 45px;
    background-color: #2563eb;
    border-radius: 10px;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 21px;
}

.info-item h3 {
    font-size: 15px;
    margin-bottom: 7px;
}

.info-item p {
    color: #cbd5e1;
    font-size: 14px;
}

/* CONTACT FORM */
.contact-form {
    padding: 45px 40px;
}

.contact-form h2 {
    font-size: 25px;
    color: #172554;
    margin-bottom: 30px;
}

.form-row {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 20px;
}

.form-group {
    display: flex;
    flex-direction: column;
    margin-bottom: 22px;
}

.form-group label {
    font-size: 14px;
    font-weight: 600;
    color: #333;
    margin-bottom: 10px;
}

.form-group input,
.form-group textarea {
    width: 100%;
    padding: 14px;
    border: 1px solid #e2e8f0;
    border-radius: 8px;
    outline: none;
    font-size: 14px;
    font-family: inherit;
    background-color: #f8fafc;
    transition: 0.3s;
}

.form-group input:focus,
.form-group textarea:focus {
    border-color: #2563eb;
    background-color: #ffffff;
}

.form-group textarea {
    resize: vertical;
}

.submit-button {
    border: none;
    background-color: #2563eb;
    color: #ffffff;
    padding: 15px 25px;
    border-radius: 8px;
    font-size: 15px;
    font-weight: 600;
    cursor: pointer;
    transition: 0.3s;
}

.submit-button:hover {
    background-color: #1d4ed8;
    transform: translateY(-2px);
}

/* FOOTER */
.footer {
    background-color: #ffffff;
    border-top: 1px solid #eeeeee;
    padding: 25px 0;
    text-align: center;
}

.footer p {
    color: #777;
    font-size: 14px;
}

/* RESPONSIVE DESIGN */
@media (max-width: 768px) {

    .nav-container {
        flex-direction: column;
        gap: 20px;
    }

    .navbar {
        gap: 20px;
    }

    .contact-section {
        padding: 50px 0;
    }

    .section-heading h1 {
        font-size: 35px;
    }

    .contact-wrapper {
        grid-template-columns: 1fr;
    }

    .form-row {
        grid-template-columns: 1fr;
        gap: 0;
    }

    .contact-info,
    .contact-form {
        padding: 30px 25px;
    }
}

@media (max-width: 480px) {

    .nav-button {
        display: none;
    }

    .section-heading h1 {
        font-size: 30px;
    }

    .navbar {
        gap: 15px;
    }
}
