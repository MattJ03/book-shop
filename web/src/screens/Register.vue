<template>
<div class="container">
    <div class="register-card">
        <h2 class="register-title">Register Account</h2>
        <div class="user-details">
            <div class="field">
                <span class="register-field">Email</span>
            </div>
        </div>

    </div>

</div>
</template>
<script setup>
import { ref, reactive, computed } from 'vue';
</script>
<style scoped>
.container {
    display: flex;
    width: 100%;

    flex-direction: column;
}
.register-card {
    display: flex;
    flex-direction: column;
    margin: auto;
    width: 50%;
    background-color: #23293A;
}
.register-title {
    margin-left: auto;
    margin-right: auto;
    color: #ffffff;
}
.user-details {
    display: flex;
    flex-direction: column;
    margin-left: 18px;
    margin-top: 60px;
}
.field {
    display: flex;
    flex-direction: column;
    gap: 2px;
}
</style>