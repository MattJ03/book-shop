<template>
<NavBar></NavBar>
<div class="container">
<form class="list-form">
    <div class="img-wrapper">
        <img :src="book" class="book-img" alt="book"/>
        <div class="form-details">

        </div>
    </div>
</form>
</div>
</template>
<script setup>
import NavBar from '../components/NavBar.vue';
import book from '../assets/book.png';
</script>
<style scoped>
.container {
    display: flex;
    width: 100%;
}
.list-form {
    margin:auto;
    width: 40%;
    background-color: #0000ff;
    height: auto;
    margin-top: 120px;
    border-radius: 12px;
}
.img-wrapper {
    display: flex;
    justify-content: center;
    overflow: hidden;
    width: 100%;
    height: 120px;
    
}
.book-img {
   object-fit: contain;
    height: 120px;
}
.form-details {
    display: flex;
    flex-direction: column;
    margin-top: 50px;
    margin-left: 12px;
}
</style>