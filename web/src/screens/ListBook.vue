<template>
<NavBar></NavBar>
<div class="container">
<form class="list-form" @submit.prevent="sendBookListing(formDetails)">
    <div class="img-wrapper">
        <img :src="book" class="book-img" alt="book"/>
        </div>
        <div class="form-details">
            <div class="field">
                <span class="listing-question">Title</span>
                <input type="text" class="listing-input" v-model="formDetails.title"/>
            </div>
            <div class="field">
                <span class="listing-question">Author</span>
                <input type="text" class="listing-input" v-model="formDetails.author"/>
            </div>
            <div class="field">
                <span class="listing-question">Genre</span>
                <input type="text" class="listing-input" v-model="formDetails.genre"/>
            </div>
            <div class="field">
                <span class="listing-question">Number of pages</span>
                <input type="number" class="number-pages-input" v-model="formDetails.totalPages"/>
            </div>
            <div class="field">
                <input type="file" class="drag-file-wrapper"/>
            </div>
        </div>
        <div class="buttons-wrapper">
            <button class="post-btn">Post</button>
        </div>
</form>
</div>
</template>
<script setup>
import { ref, reactive, computed } from 'vue';
import NavBar from '../components/NavBar.vue';
import book from '../assets/book.png';
import { useBookStore } from '../stores/BookStore.js';
import router from '../router/index';

const loading = ref(false);
const error = ref(null);
const formDetails = reactive({
    title: '',
    author: '',
    genre: '',
    totalPages: null,
    selectedFile: null,
});
const bookStore = useBookStore();

async function sendBookListing(form) {
    loading.value = true;
    try {
        await bookStore.postBook(form);
       await router.push({
        name: 'home',
       });
    } catch(err) {
        error.value = err.response?.data?.message || 'failed to post book';
    } finally {
        loading.value = false;
    }
}

</script>
<style scoped>
.container {
    display: flex;
    width: 100%;
}
.list-form {
    margin:auto;
    width: 30%;
    justify-content: center;
    background-color: #8F7258;
    height: auto;
    margin-top: 120px;
    border-radius: 12px;
}
.img-wrapper {
    display: flex;
    justify-content: center;
    overflow: hidden;
    width: 100%;
    height: 100px;
    
}
.book-img {
   object-fit: contain;
    height: 120px;
    width: 100px;
    border-radius: 60px;
}
.form-details {
    display: flex;
    flex-direction: column;
    margin-top: 50px;
    margin-left: 12px;
    gap: 26px;
}
.field {
    display: flex;
    flex-direction: column;
    width: 100%;
    gap: 3px;
}
.listing-question {
    font-size: 16px;
    color: #ffffff;
}
.listing-input {
    height: 45px;
    border-radius: 10px;
    width: 50%;
    border: none;
    padding-left: 8px;
    font-size: 13px;
}
.listing-input:hover {
    border: 1px solid #ff0000;
}
.listing-input:focus {
    border: 1px solid #ff0000;
}
.number-pages-input {
    height: 45px;
    border-radius: 10px;
    width: 15%;
    border: none;
    padding-left: 8px;
    font-size: 13px;

}
.buttons-wrapper {
    display: flex;
    width: 100%;
    margin-top: 40px;
    margin-left: 12px;
    padding-bottom: 28px;
}
.post-btn {
    border-radius: 12px;
    background-color: #ffffff;
    height: 45px;
    width: 85px;
    padding: 3px 16px;
    font-size: 15px;
    border: 1px solid #ffffff;
}
.post-btn:hover {
    background-color: #a9a9a9;
    border: 1px solid #a9a9a9;
    cursor: pointer;
}
.drag-file-wrapper {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    gap: 8px;
    min-height: 120px;
    border: 2px dashed #2d6e53;
    border-radius: 12px;
    background-color: #ffffff;
    cursor: pointer;
    text-align: center;
    width: 60%;
    box-sizing: border-box;
}
</style>